using Snotra.Configuration;
using Snotra.Models;
using Snotra.Parsing;

namespace Snotra.Sources.Kinds.Llms;

/// <summary>A site that publishes llms.txt: the index, the full text and per-page markdown are mirrored.</summary>
public sealed class LlmsSource : IDocSource
{
    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ConditionalFetcher? _fetcher;

    public LlmsSource(SourceDefinition definition, SourceStore store, SnotraOptions options, ConditionalFetcher? fetcher = null)
    {
        Definition = definition;
        _store = store;
        _options = options;
        _fetcher = fetcher;
    }

    public SourceDefinition Definition { get; }

    public SourceKind Kind => SourceKind.Llms;

    public bool IsSearchable => true;

    public bool HasIndex => true;

    public IReadOnlyList<PageEntry>? ListPages()
    {
        var index = ReadIndex();
        return index is null ? null : LlmsPageIndex.Parse(index);
    }

    public string? ReadCachedPage(string path)
    {
        var normalized = SourceStore.NormalizePagePath(path);
        if (normalized is null)
        {
            return null;
        }

        var cached = _store.ReadText(_store.PageFilePath(Definition, normalized));
        if (cached is not null)
        {
            return PageText.Clean(cached);
        }

        var fullText = _store.ReadFile(Definition, LlmsFiles.FullText);
        if (fullText is null)
        {
            return null;
        }

        var page = PageExtractor.FromFrontMatter(fullText, normalized);
        if (page is not null)
        {
            return PageText.Clean(page);
        }

        var title = FindTitle(normalized);
        var section = title is null ? null : PageExtractor.FromHeading(fullText, title);
        return section is null ? null : PageText.Clean(section);
    }

    public Task<PageRead> ReadPageAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(PageRead.Of(ReadCachedPage(path)));

    public DateTimeOffset? GetLastFetched()
    {
        var files = _store.ReadMetadata(Definition)?.Files;
        return files is not null && files.TryGetValue(LlmsFiles.Index, out var entry) ? entry.FetchedAt : null;
    }

    public async Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken)
    {
        if (_fetcher is null)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, "fetching is not available in this mode");
        }

        var now = _fetcher.Now;
        var existing = _store.ReadMetadata(Definition);
        var known = existing?.Files ?? new Dictionary<string, FileMetadata>();
        var outcomes = new List<FileSync>();

        var index = await _fetcher.SyncFileAsync(Definition, LlmsFiles.Index, optional: false, known, now, cancellationToken);
        outcomes.Add(index);
        if (index.Kind == SyncKind.Failed && !index.HasLocalCopy)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, index.Error, index.NotFoundOnServer);
        }

        outcomes.Add(await _fetcher.SyncFileAsync(Definition, LlmsFiles.FullText, optional: true, known, now, cancellationToken));
        outcomes.AddRange(await SyncPagesAsync(_fetcher, known, now, cancellationToken));

        Mirror.PersistMetadata(_store, Definition, existing, known, outcomes);
        return Mirror.Summarize(Definition, outcomes);
    }

    private string? ReadIndex() => _store.ReadFile(Definition, LlmsFiles.Index);

    private string? FindTitle(string normalizedPagePath)
    {
        var index = ReadIndex();
        if (index is null)
        {
            return null;
        }

        foreach (var link in LlmsPageIndex.Parse(index))
        {
            if (string.Equals(link.Path, normalizedPagePath, StringComparison.Ordinal))
            {
                return link.Title;
            }
        }

        return null;
    }

    private async Task<IReadOnlyList<FileSync>> SyncPagesAsync(
        ConditionalFetcher fetcher,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var index = ReadIndex();
        if (index is null)
        {
            return [];
        }

        var fetches = LlmsPageIndex.MirrorPaths(index)
            .Select(SourceStore.NormalizePagePath)
            .OfType<string>()
            .Select(normalized => new PageFetch($"{SourceStore.PagesDirectoryName}/{normalized.TrimStart('/')}", normalized));

        return await Mirror.SyncPagesAsync(fetcher, Definition, fetches, known, now, _options.PageParallelism, cancellationToken);
    }
}
