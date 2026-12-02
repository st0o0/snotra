using System.Collections.Concurrent;
using Snotra.Models;

namespace Snotra.Sources;

/// <summary>What every mirroring kind does around its own list of files: sync pages in parallel, remember the outcome, summarise it.</summary>
internal static class Mirror
{
    public static async Task<IReadOnlyList<FileSync>> SyncPagesAsync(
        ConditionalFetcher fetcher,
        SourceDefinition source,
        IEnumerable<PageFetch> pages,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        int parallelism,
        CancellationToken cancellationToken)
    {
        var synced = new ConcurrentBag<FileSync>();
        var parallel = new ParallelOptions
        {
            MaxDegreeOfParallelism = parallelism,
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(pages, parallel, async (page, ct) =>
            synced.Add(await fetcher.SyncFileAsync(source, page.RelativePath, optional: true, known, now, ct, page.RemotePath, page.Options)));

        return [.. synced];
    }

    public static void PersistMetadata(
        SourceStore store,
        SourceDefinition source,
        SourceMetadata? existing,
        IReadOnlyDictionary<string, FileMetadata> known,
        IReadOnlyList<FileSync> outcomes)
    {
        if (outcomes.All(o => o.Kind == SyncKind.Fresh))
        {
            return;
        }

        var files = new Dictionary<string, FileMetadata>(known, StringComparer.Ordinal);
        foreach (var outcome in outcomes)
        {
            if (outcome.Kind != SyncKind.Failed && outcome.Entry is not null)
            {
                files[outcome.Path] = outcome.Entry;
            }
        }

        store.WriteMetadata(source, new SourceMetadata(files, existing?.Kind));
    }

    public static SourceRefreshResult Summarize(SourceDefinition source, IReadOnlyList<FileSync> outcomes)
    {
        var downloaded = outcomes.Count(o => o.Kind == SyncKind.Downloaded);
        if (downloaded > 0)
        {
            return new SourceRefreshResult(source, RefreshOutcome.Fetched, $"{downloaded} file(s) updated");
        }

        var failure = outcomes.FirstOrDefault(o => o.Kind == SyncKind.Failed);
        if (failure is not null)
        {
            return new SourceRefreshResult(source, RefreshOutcome.Unchanged, $"kept the cached copy: {failure.Error}");
        }

        var reason = outcomes.All(o => o.Kind == SyncKind.Fresh) ? "cache is fresh" : "not modified";
        return new SourceRefreshResult(source, RefreshOutcome.Unchanged, reason);
    }
}
