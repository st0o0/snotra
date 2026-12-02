using Snotra.Models;

namespace Snotra.Sources;

public sealed class RefreshCommand
{
    private readonly SourceRegistry _registry;
    private readonly SourceRefresher _refresher;
    private readonly TextWriter _output;

    public RefreshCommand(SourceRegistry registry, SourceRefresher refresher, TextWriter output)
    {
        _registry = registry;
        _refresher = refresher;
        _output = output;
    }

    public async Task<int> RunAsync(string workingDirectory, CancellationToken cancellationToken)
    {
        var sources = _registry.Load(workingDirectory);
        if (sources.Count == 0)
        {
            await _output.WriteLineAsync("no sources configured (add a .snotra.json to the repository)");
            return 0;
        }

        var results = await _refresher.RefreshAsync(sources, cancellationToken);
        foreach (var result in results)
        {
            var outcome = RefreshOutcomeText.ToText(result.Outcome);
            var line = result.Reason is null ? $"{result.Source.Name}: {outcome}" : $"{result.Source.Name}: {outcome} ({result.Reason})";
            await _output.WriteLineAsync(line);
        }

        return results.Any(r => r.Outcome == RefreshOutcome.Failed) ? 1 : 0;
    }
}
