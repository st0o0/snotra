using Snotra.Configuration;
using Snotra.Models;
using Snotra.Parsing;

namespace Snotra.Sources.Kinds.Negotiated;

/// <summary>
/// A site that answers <c>Accept: text/markdown</c> for any page. Pages are fetched when they are asked for and cached
/// after the first read; only the optional index is refreshed, so the source is not mirrored and not searchable.
/// </summary>
public sealed class NegotiatedSource : IDocSource
{
    internal const string MarkdownMediaType = "text/markdown";
    internal const string IndexFile = "index.json";

    private readonly SourceStore _store;
    private readonly ConditionalFetcher? _fetcher;
    private readonly Lock _metadataLock = new();

    public NegotiatedSource(SourceDefinition definition, SourceStore store, ConditionalFetcher? fetcher = null)
    {
        Definition = definition;
        _store = store;
        _fetcher = fetcher;
    }

    public SourceDefinition Definition { get; }

    public SourceKind Kind => SourceKind.Negotiated;

    public bool IsSearchable => false;

    public bool HasIndex => Definition.Index is not null;

    public IReadOnlyList<PageEntry>? ListPages()
    {
        if (Definition.Index is null)
        {
            return null;
        }

        var json = _store.ReadFile(Definition, IndexFile);
        return json is null ? null : NegotiatedIndex.Parse(json, Definition.Url, Definition.Index);
    }

    public string? ReadCachedPage(string path)
    {
        var relative = PageCachePaths.Markdown(SourceStore.NormalizePagePath(path));
        var text = relative is null ? null : _store.ReadFile(Definition, relative);
        return text is null ? null : PageText.Clean(text);
    }

    public async Task<PageRead> ReadPageAsync(string path, CancellationToken cancellationToken)
    {
        var normalized = SourceStore.NormalizePagePath(path);
        var relative = PageCachePaths.Markdown(normalized);
        if (normalized is null || relative is null)
        {
            return new PageRead(null, $"'{path}' is not a valid page path");
        }

        if (_fetcher is null)
        {
            return PageRead.Of(ReadCachedPage(path));
        }

        var known = _store.ReadMetadata(Definition)?.Files ?? new Dictionary<string, FileMetadata>();
        var options = new FetchOptions(ConditionalFetcher.Resolve(Definition.Url, normalized.TrimStart('/')), MarkdownMediaType, [MarkdownMediaType]);
        var outcome = await _fetcher.SyncFileAsync(Definition, relative, optional: false, known, _fetcher.Now, cancellationToken, options: options);

        if (outcome.Kind != SyncKind.Failed)
        {
            Remember(outcome);
            return PageRead.Of(ReadCachedPage(path));
        }

        // A failed refetch keeps serving the copy the source already has.
        return outcome.HasLocalCopy ? PageRead.Of(ReadCachedPage(path)) : new PageRead(null, outcome.Error);
    }

    public async Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken)
    {
        if (Definition.Index is null)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Unchanged, "pages are fetched when read, nothing to refresh");
        }

        if (_fetcher is null)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, "fetching is not available in this mode");
        }

        var existing = _store.ReadMetadata(Definition);
        var known = existing?.Files ?? new Dictionary<string, FileMetadata>();
        var options = new FetchOptions(Definition.Index);
        var index = await _fetcher.SyncFileAsync(Definition, IndexFile, optional: false, known, _fetcher.Now, cancellationToken, options: options);
        if (index.Kind == SyncKind.Failed && !index.HasLocalCopy)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, index.Error, index.NotFoundOnServer);
        }

        Remember(index);
        return Mirror.Summarize(Definition, [index]);
    }

    private void Remember(FileSync outcome)
    {
        lock (_metadataLock)
        {
            var existing = _store.ReadMetadata(Definition);
            Mirror.PersistMetadata(_store, Definition, existing, existing?.Files ?? new Dictionary<string, FileMetadata>(), [outcome]);
        }
    }
}
