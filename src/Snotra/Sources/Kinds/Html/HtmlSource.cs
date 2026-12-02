using Snotra.Configuration;
using Snotra.Models;
using Snotra.Parsing;

namespace Snotra.Sources.Kinds.Html;

/// <summary>
/// Any website: the pages come from the <c>pages</c> list of the source entry or from <c>sitemap.xml</c> (one level of
/// sitemap index, else the <c>Sitemap:</c> lines of robots.txt), are converted from HTML to markdown when they are fetched,
/// and are mirrored up to a limit.
/// </summary>
public sealed class HtmlSource : IDocSource
{
    private const string SitemapFile = "sitemap.xml";
    private const string SitemapsDirectory = "sitemaps";
    private const int MaxChildSitemaps = 50;
    private const int MaxFileNameLength = 100;

    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ConditionalFetcher? _fetcher;

    public HtmlSource(SourceDefinition definition, SourceStore store, SnotraOptions options, ConditionalFetcher? fetcher = null)
    {
        Definition = definition;
        _store = store;
        _options = options;
        _fetcher = fetcher;
    }

    public SourceDefinition Definition { get; }

    public SourceKind Kind => SourceKind.Html;

    public bool IsSearchable => true;

    public bool HasIndex => true;

    public IReadOnlyList<PageEntry>? ListPages()
    {
        var candidates = Candidates();
        if (candidates is null)
        {
            return null;
        }

        var plan = HtmlMirror.Plan(Definition.Url, candidates, HtmlMirror.ReadRobots(_store, Definition), _options.HtmlPageLimit);
        var pages = new List<PageEntry>();
        foreach (var path in plan.Pages)
        {
            var text = ReadCachedPage(path);
            if (text is not null)
            {
                pages.Add(new PageEntry(TitleOf(text, path), path, null, null));
            }
        }

        return pages.Count == 0 ? null : pages;
    }

    public string? ReadCachedPage(string path)
    {
        var file = PageCachePaths.Markdown(HtmlPagePaths.Normalize(path));
        return file is null ? null : _store.ReadFile(Definition, file);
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

        var robots = await HtmlMirror.SyncRobotsAsync(_fetcher, _store, Definition, known, now, outcomes, cancellationToken);
        if (Definition.Pages is null && !await SyncSitemapsAsync(_fetcher, robots, known, now, outcomes, cancellationToken))
        {
            return new SourceRefreshResult(Definition, RefreshOutcome.Failed, $"no sitemap.xml at {Definition.Url} and no Sitemap line in robots.txt", IndexMissing: true);
        }

        var candidates = Candidates() ?? [];
        if (candidates.Count == 0)
        {
            return Failed($"the sitemap lists no pages inside {Definition.Url}");
        }

        var plan = HtmlMirror.Plan(Definition.Url, candidates, robots, _options.HtmlPageLimit);
        outcomes.AddRange(await HtmlMirror.SyncPagesAsync(_fetcher, Definition, plan, p => PageCachePaths.Markdown(p), known, now, _options.PageParallelism, cancellationToken));

        Mirror.PersistMetadata(_store, Definition, existing, known, outcomes);
        return HtmlMirror.Summarize(Definition, outcomes, plan);
    }

    private static string TitleOf(string markdown, string path)
    {
        foreach (var line in markdown.Split('\n'))
        {
            if (line.StartsWith("# ", StringComparison.Ordinal))
            {
                return line[2..].Trim();
            }
        }

        var name = Uri.UnescapeDataString(path.TrimEnd('/')[(path.TrimEnd('/').LastIndexOf('/') + 1)..]);
        return name.Length == 0 ? "/" : name;
    }

    private static string SitemapCacheFile(Uri url)
    {
        var name = new string([.. (url.Host + url.AbsolutePath).Select(c => char.IsAsciiLetterOrDigit(c) ? c : '_')]);
        return $"{SitemapsDirectory}/{(name.Length > MaxFileNameLength ? name[..MaxFileNameLength] : name)}.xml";
    }

    /// <summary>Cache only: every page the source's index names inside the base URL, null when no index is cached.</summary>
    private List<string>? Candidates()
    {
        if (Definition.Pages is { } listed)
        {
            return [.. listed.Select(p => HtmlPagePaths.FromLink(Definition.Url, p)).OfType<string>()];
        }

        var roots = RootSitemapFiles();
        if (roots.Count == 0)
        {
            return null;
        }

        var urls = new List<Uri>();
        foreach (var root in roots)
        {
            var contents = SitemapReader.Parse(_store.ReadFile(Definition, root) ?? string.Empty);
            urls.AddRange(contents.Pages);
            foreach (var child in contents.Sitemaps.Take(MaxChildSitemaps))
            {
                urls.AddRange(SitemapReader.Parse(_store.ReadFile(Definition, SitemapCacheFile(child)) ?? string.Empty).Pages);
            }
        }

        return [.. urls.Select(u => SourceUrls.RelativePath(Definition.Url, u)).OfType<string>().Select(HtmlPagePaths.Normalize).OfType<string>()];
    }

    /// <summary>Cache only: <c>sitemap.xml</c> when it is cached, else the sitemaps robots.txt names that are cached.</summary>
    private List<string> RootSitemapFiles()
    {
        if (_store.ReadFile(Definition, SitemapFile) is not null)
        {
            return [SitemapFile];
        }

        return [.. HtmlMirror.ReadRobots(_store, Definition).Sitemaps
            .Select(SitemapCacheFile)
            .Where(f => _store.ReadFile(Definition, f) is not null)];
    }

    private async Task<bool> SyncSitemapsAsync(
        ConditionalFetcher fetcher,
        RobotsRules robots,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        List<FileSync> outcomes,
        CancellationToken cancellationToken)
    {
        var root = ConditionalFetcher.Resolve(Definition.Url, SitemapFile);
        outcomes.Add(await fetcher.SyncFileAsync(Definition, SitemapFile, optional: true, known, now, cancellationToken, options: new FetchOptions(root)));
        if (_store.ReadFile(Definition, SitemapFile) is null)
        {
            foreach (var url in robots.Sitemaps)
            {
                outcomes.Add(await fetcher.SyncFileAsync(Definition, SitemapCacheFile(url), optional: true, known, now, cancellationToken, options: new FetchOptions(url)));
            }
        }

        var roots = RootSitemapFiles();
        foreach (var file in roots)
        {
            var contents = SitemapReader.Parse(_store.ReadFile(Definition, file) ?? string.Empty);
            foreach (var child in contents.Sitemaps.Take(MaxChildSitemaps))
            {
                outcomes.Add(await fetcher.SyncFileAsync(Definition, SitemapCacheFile(child), optional: true, known, now, cancellationToken, options: new FetchOptions(child)));
            }
        }

        return roots.Count > 0;
    }

    private SourceRefreshResult Failed(string reason) => new(Definition, RefreshOutcome.Failed, reason);
}
