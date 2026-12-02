using Microsoft.Extensions.Logging;
using Snotra.Models;

namespace Snotra.Sources;

public sealed partial class SourceRefresher
{
    private readonly DocSourceFactory _factory;
    private readonly KindProber _prober;
    private readonly SourceStore _store;
    private readonly ILogger<SourceRefresher> _logger;

    public SourceRefresher(DocSourceFactory factory, KindProber prober, SourceStore store, ILogger<SourceRefresher> logger)
    {
        _factory = factory;
        _prober = prober;
        _store = store;
        _logger = logger;
    }

    public async Task<IReadOnlyList<SourceRefreshResult>> RefreshAsync(
        IReadOnlyList<SourceDefinition> sources,
        CancellationToken cancellationToken)
    {
        var results = new List<SourceRefreshResult>(sources.Count);
        foreach (var source in sources)
        {
            results.Add(await RefreshSourceAsync(source, cancellationToken));
        }

        return results;
    }

    private async Task<SourceRefreshResult> RefreshSourceAsync(SourceDefinition source, CancellationToken cancellationToken)
    {
        try
        {
            var kind = _factory.ResolveKind(source);
            return kind is null
                ? await ProbeAndRefreshAsync(source, cancellationToken)
                : await _factory.Create(source, kind.Value).RefreshAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.RefreshFailed(_logger, source.Name, ex.Message);
            return new SourceRefreshResult(source, RefreshOutcome.Failed, ex.Message);
        }
    }

    // The llms.txt probe is the refresh of the llms kind: a site that has one is mirrored without an extra request.
    private async Task<SourceRefreshResult> ProbeAndRefreshAsync(SourceDefinition source, CancellationToken cancellationToken)
    {
        var llms = await _factory.Create(source, SourceKind.Llms).RefreshAsync(cancellationToken);
        if (llms.Outcome != RefreshOutcome.Failed)
        {
            RememberKind(source, SourceKind.Llms);
            return llms;
        }

        if (!llms.IndexMissing)
        {
            return llms;
        }

        var probe = await _prober.ProbeAsync(source, cancellationToken);
        if (probe.Kind is null)
        {
            var tried = string.Join("; ", [$"llms.txt: {llms.Reason}", .. probe.Attempts]);
            return new SourceRefreshResult(source, RefreshOutcome.Failed, $"no usable kind found, tried {tried}");
        }

        if (_factory.Supports(probe.Kind.Value))
        {
            RememberKind(source, probe.Kind.Value);
        }

        return await _factory.Create(source, probe.Kind.Value).RefreshAsync(cancellationToken);
    }

    private void RememberKind(SourceDefinition source, SourceKind kind)
    {
        var existing = _store.ReadMetadata(source);
        _store.WriteMetadata(source, new SourceMetadata(existing?.Files, kind));
    }

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Warning, Message = "Refresh of source {Source} failed: {Error}")]
        public static partial void RefreshFailed(ILogger logger, string source, string error);
    }
}
