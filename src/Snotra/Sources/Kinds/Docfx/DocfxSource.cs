using Microsoft.Extensions.Logging;
using Snotra.Configuration;
using Snotra.Models;
using Snotra.Parsing;
using Snotra.Sources.Kinds.Html;

namespace Snotra.Sources.Kinds.Docfx;

/// <summary>
/// A DocFX site: pages come from <c>toc.json</c> (following nested tables of contents), their markdown
/// from a configured base URL that holds the sources, usually a raw repository.
/// </summary>
public sealed partial class DocfxSource : IDocSource
{
    private const int MaxTocDepth = 8;
    private const int MaxIncludedFiles = 500;
    private const string IncludesDirectoryName = "includes";

    private static readonly System.Buffers.SearchValues<char> _unsafePathCharacters = System.Buffers.SearchValues.Create(":*?\"<>|");

    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ConditionalFetcher? _fetcher;
    private readonly ILogger<DocfxSource> _logger;

    public DocfxSource(
        SourceDefinition definition,
        SourceStore store,
        SnotraOptions options,
        ILogger<DocfxSource> logger,
        ConditionalFetcher? fetcher = null)
    {
        Definition = definition;
        _store = store;
        _options = options;
        _logger = logger;
        _fetcher = fetcher;
    }

    public SourceDefinition Definition { get; }

    public SourceKind Kind => SourceKind.Docfx;

    public bool IsSearchable => true;

    public bool HasIndex => true;

    public IReadOnlyList<PageEntry>? ListPages()
    {
        var pages = TocPages();
        // Converted pages are mirrored up to a limit, so only the ones that were fetched are listed.
        return pages is null || Definition.Markdown is not null
            ? pages
            : [.. pages.Where(p => CachePath(p.Path) is { } file && _store.FileExists(_store.FilePath(Definition, file)))];
    }

    private List<PageEntry>? TocPages()
    {
        var root = _store.ReadFile(Definition, DocfxToc.FileName);
        if (root is null)
        {
            return null;
        }

        var pages = new List<PageEntry>();
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal) { DocfxToc.FileName };
        var queue = new Queue<(string Toc, string Json, int Depth)>();
        queue.Enqueue((DocfxToc.FileName, root, 0));

        while (queue.TryDequeue(out var current))
        {
            var contents = DocfxToc.Parse(current.Json, Definition.Url, DocfxToc.DirectoryOf(Slashed(current.Toc)));
            AddPages(pages, positions, contents.Pages);
            if (current.Depth >= MaxTocDepth)
            {
                continue;
            }

            foreach (var nested in contents.NestedTocs.Select(t => t.TrimStart('/')).Where(visited.Add))
            {
                var json = _store.ReadFile(Definition, nested);
                if (json is not null)
                {
                    queue.Enqueue((nested, json, current.Depth + 1));
                }
            }
        }

        return pages;
    }

    // A page that a parent entry links without a section is listed once, under the section a table of contents gives it.
    private static void AddPages(List<PageEntry> pages, Dictionary<string, int> positions, IEnumerable<PageEntry> found)
    {
        foreach (var page in found)
        {
            if (!positions.TryGetValue(page.Path, out var position))
            {
                positions[page.Path] = pages.Count;
                pages.Add(page);
            }
            else if (pages[position].Section is null && page.Section is not null)
            {
                pages[position] = page;
            }
        }
    }

    public string? ReadCachedPage(string path)
    {
        var relative = CachePath(path);
        var text = relative is null ? null : _store.ReadFile(Definition, relative);
        if (text is null)
        {
            return null;
        }

        // Pages converted from HTML are already plain markdown.
        return Definition.Markdown is not { } markdown
            ? PageText.Clean(text)
            : DocfxMarkdown.Convert(
                PageText.Clean(text),
                file => IncludeLocation(path, file, markdown) is { } include ? _store.ReadFile(Definition, include.CachePath) : null);
    }

    public Task<PageRead> ReadPageAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(PageRead.Of(ReadCachedPage(path)));

    public async Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken)
    {
        if (_fetcher is null)
        {
            return Failed("fetching is not available in this mode");
        }

        var now = _fetcher.Now;
        var existing = _store.ReadMetadata(Definition);
        var known = existing?.Files ?? new Dictionary<string, FileMetadata>();
        var outcomes = new List<FileSync>();

        var root = await _fetcher.SyncFileAsync(Definition, DocfxToc.FileName, optional: false, known, now, cancellationToken);
        outcomes.Add(root);
        if (root.Kind == SyncKind.Failed && !root.HasLocalCopy)
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, root.Error, root.NotFoundOnServer);
        }

        outcomes.AddRange(await SyncNestedTocsAsync(_fetcher, known, now, cancellationToken));

        var tocPages = TocPages() ?? [];
        if (Definition.Markdown is not { } markdown)
        {
            return await RefreshAsHtmlAsync(_fetcher, tocPages, existing, known, now, outcomes, cancellationToken);
        }

        var fetches = tocPages.Select(p => PageFetchFor(p.Path, markdown)).OfType<PageFetch>();
        var pages = await Mirror.SyncPagesAsync(_fetcher, Definition, fetches, known, now, _options.PageParallelism, cancellationToken);
        outcomes.AddRange(pages);
        foreach (var missing in pages.Where(o => o.Kind == SyncKind.Missing))
        {
            Log.MarkdownMissing(_logger, Definition.Name, missing.Path);
        }

        outcomes.AddRange(await SyncIncludesAsync(_fetcher, tocPages, markdown, known, now, cancellationToken));

        Mirror.PersistMetadata(_store, Definition, existing, known, outcomes);
        return Mirror.Summarize(Definition, outcomes);
    }

    // The code a page includes lives in files next to the markdown sources; they are mirrored so that a page shows the code.
    private async Task<IReadOnlyList<FileSync>> SyncIncludesAsync(
        ConditionalFetcher fetcher,
        IReadOnlyList<PageEntry> tocPages,
        Uri markdown,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var fetches = new Dictionary<string, PageFetch>(StringComparer.Ordinal);
        foreach (var page in tocPages)
        {
            var text = CachePath(page.Path) is { } file ? _store.ReadFile(Definition, file) : null;
            if (text is null)
            {
                continue;
            }

            foreach (var include in DocfxCodeIncludes.Files(text).Select(f => IncludeLocation(page.Path, f, markdown)).OfType<IncludedFile>())
            {
                if (fetches.Count < MaxIncludedFiles)
                {
                    fetches.TryAdd(include.CachePath, new PageFetch(include.CachePath, Options: new FetchOptions(include.Url)));
                }
            }
        }

        var includes = await Mirror.SyncPagesAsync(fetcher, Definition, fetches.Values, known, now, _options.PageParallelism, cancellationToken);
        foreach (var missing in includes.Where(o => o.Kind == SyncKind.Missing))
        {
            Log.IncludeMissing(_logger, Definition.Name, missing.Path);
        }

        return includes;
    }

    /// <summary>
    /// Where a file that a page includes is fetched from and cached. The path is resolved against the markdown source of the
    /// page; a file on another host than the markdown sources is not followed.
    /// </summary>
    private static IncludedFile? IncludeLocation(string pagePath, string file, Uri markdownBase)
    {
        var relative = CachePath(pagePath);
        if (relative is null)
        {
            return null;
        }

        var pageUrl = ConditionalFetcher.Resolve(markdownBase, relative[(SourceStore.PagesDirectoryName.Length + 1)..]);
        if (!Uri.TryCreate(pageUrl, file, out var url)
            || !string.Equals(url.Scheme, markdownBase.Scheme, StringComparison.Ordinal)
            || !string.Equals(url.Host, markdownBase.Host, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var path = SourceStore.NormalizePagePath(Uri.UnescapeDataString(url.AbsolutePath));
        return path is null || path.AsSpan().IndexOfAny(_unsafePathCharacters) >= 0
            ? null
            : new IncludedFile($"{IncludesDirectoryName}{path}", url);
    }

    // Without a markdown base the pages of the table of contents are fetched as HTML and converted, up to the html page limit.
    private async Task<SourceRefreshResult> RefreshAsHtmlAsync(
        ConditionalFetcher fetcher,
        IReadOnlyList<PageEntry> tocPages,
        SourceMetadata? existing,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        List<FileSync> outcomes,
        CancellationToken cancellationToken)
    {
        var robots = await HtmlMirror.SyncRobotsAsync(fetcher, _store, Definition, known, now, outcomes, cancellationToken);
        var paths = tocPages.Select(p => HtmlPagePaths.Normalize(p.Path)).OfType<string>();
        var plan = HtmlMirror.Plan(Definition.Url, paths, robots, _options.HtmlPageLimit);

        var pages = await HtmlMirror.SyncPagesAsync(fetcher, Definition, plan, CachePath, known, now, _options.PageParallelism, cancellationToken);
        outcomes.AddRange(pages);
        foreach (var missing in pages.Where(o => o.Kind == SyncKind.Missing))
        {
            Log.PageMissing(_logger, Definition.Name, missing.Path);
        }

        Mirror.PersistMetadata(_store, Definition, existing, known, outcomes);
        return HtmlMirror.Summarize(Definition, outcomes, plan);
    }

    private async Task<List<FileSync>> SyncNestedTocsAsync(
        ConditionalFetcher fetcher,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var outcomes = new List<FileSync>();
        var visited = new HashSet<string>(StringComparer.Ordinal) { DocfxToc.FileName };
        var queue = new Queue<(string Toc, int Depth)>();
        queue.Enqueue((DocfxToc.FileName, 0));

        while (queue.TryDequeue(out var current))
        {
            var json = _store.ReadFile(Definition, current.Toc);
            if (json is null || current.Depth >= MaxTocDepth)
            {
                continue;
            }

            var contents = DocfxToc.Parse(json, Definition.Url, DocfxToc.DirectoryOf(Slashed(current.Toc)));
            foreach (var nested in contents.NestedTocs.Select(t => t.TrimStart('/')).Where(visited.Add))
            {
                var outcome = await fetcher.SyncFileAsync(Definition, nested, optional: true, known, now, cancellationToken);
                outcomes.Add(outcome);
                if (outcome.Kind == SyncKind.Missing)
                {
                    Log.TocMissing(_logger, Definition.Name, nested);
                }

                queue.Enqueue((nested, current.Depth + 1));
            }
        }

        return outcomes;
    }

    private PageFetch? PageFetchFor(string path, Uri markdownBase)
    {
        var relative = CachePath(path);
        if (relative is null)
        {
            return null;
        }

        var source = relative[(SourceStore.PagesDirectoryName.Length + 1)..];
        return new PageFetch(relative, Options: new FetchOptions(ConditionalFetcher.Resolve(markdownBase, source)));
    }

    /// <summary>The cache file of a page: its site path with the HTML extension swapped for the markdown one.</summary>
    private static string? CachePath(string path)
    {
        var normalized = SourceStore.NormalizePagePath(path);
        if (normalized is null)
        {
            return null;
        }

        foreach (var extension in new[] { ".html", ".htm" })
        {
            if (normalized.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized[..^extension.Length] + ".md";
                break;
            }
        }

        return $"{SourceStore.PagesDirectoryName}/{normalized.TrimStart('/')}";
    }

    private static string Slashed(string tocFile) => "/" + tocFile;

    private SourceRefreshResult Failed(string reason) => new(Definition, RefreshOutcome.Failed, reason);

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Information, Message = "Source {Source}: no markdown source for {Path}, skipping the page")]
        public static partial void MarkdownMissing(ILogger logger, string source, string path);

        [LoggerMessage(Level = LogLevel.Information, Message = "Source {Source}: included file {Path} does not exist, the page keeps a reference to it")]
        public static partial void IncludeMissing(ILogger logger, string source, string path);

        [LoggerMessage(Level = LogLevel.Information, Message = "Source {Source}: page {Path} does not exist, skipping it")]
        public static partial void PageMissing(ILogger logger, string source, string path);

        [LoggerMessage(Level = LogLevel.Information, Message = "Source {Source}: table of contents {Path} does not exist, skipping it")]
        public static partial void TocMissing(ILogger logger, string source, string path);
    }
}
