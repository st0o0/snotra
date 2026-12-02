using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Snotra.Lookup;
using Snotra.Models;

namespace Snotra.Sources;

public sealed partial class SourceRefreshService : BackgroundService
{
    private readonly SourceRefresher _refresher;
    private readonly ActiveSources _sources;
    private readonly DocumentationLibrary _library;
    private readonly DocSourceFactory _factory;
    private readonly ILogger<SourceRefreshService> _logger;

    public SourceRefreshService(
        SourceRefresher refresher,
        ActiveSources sources,
        DocumentationLibrary library,
        DocSourceFactory factory,
        ILogger<SourceRefreshService> logger)
    {
        _refresher = refresher;
        _sources = sources;
        _library = library;
        _factory = factory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var kindsBefore = _sources.Items.ToDictionary(s => s.Name, s => _factory.ResolveKind(s), StringComparer.Ordinal);
        var results = await _refresher.RefreshAsync(_sources.Items, stoppingToken);
        foreach (var result in results)
        {
            // A newly stored kind changes which source type serves the name, even when no file was fetched.
            if (result.Outcome == RefreshOutcome.Fetched || kindsBefore[result.Source.Name] != _factory.ResolveKind(result.Source))
            {
                _library.Invalidate(result.Source);
            }

            Log.Refreshed(_logger, result.Source.Name, result.Outcome, result.Reason ?? "-");
        }
    }

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Information, Message = "Source {Source}: {Outcome} ({Reason})")]
        public static partial void Refreshed(ILogger logger, string source, RefreshOutcome outcome, string reason);
    }
}
