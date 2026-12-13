using System.IO.Abstractions.TestingHelpers;
using Microsoft.Extensions.Time.Testing;
using Snotra.Configuration;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources.Kinds;

public sealed class HtmlSourceTests
{
    private const string CacheRoot = "C:/cache";
    private const string Site = "https://web.example";
    private const string Cached = CacheRoot + "/sources/web.example";

    private static readonly SourceDefinition _definition = new("web", new Uri(Site), SourceKind.Html);

    private readonly MockFileSystem _fs = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly StubHttpMessageHandler _handler = new();
    private readonly SourceStore _store;
    private SnotraOptions _options = new();

    public HtmlSourceTests()
    {
        _store = new SourceStore(_fs, CacheRoot);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private string[] RequestedUrls => [.. _handler.Requests.Select(r => r.Url)];

    private DocSourceFactory Factory() =>
        KindFactories.Factory(_store, KindFactories.Fetcher(new HttpClient(_handler), _store, _time, _options), null, _options);

    private IDocSource Source(SourceDefinition? definition = null) => Factory().Create(definition ?? _definition);

    private async Task<SourceRefreshResult> RefreshAsync(SourceDefinition? definition = null) =>
        await Source(definition).RefreshAsync(Ct);

    private static string Urlset(params string[] urls) =>
        $"""<?xml version="1.0"?><urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">{string.Concat(urls.Select(u => $"<url><loc>{u}</loc><lastmod>2026-01-01</lastmod></url>"))}</urlset>""";

    private static string Doc(string heading) =>
        $"<html><head><title>{heading} | Web</title></head><body><nav>menu</nav><main><h1>{heading}</h1><p>About {heading}.</p></main><footer>foot</footer></body></html>";

    private void ServeSitemap(params string[] paths) =>
        _handler.Serve($"{Site}/sitemap.xml", Urlset([.. paths.Select(p => Site + p)]), "\"sm\"", "application/xml");

    private void ServePage(string path, string? html = null) =>
        _handler.Serve($"{Site}{path}", html ?? Doc(path.Trim('/')), $"\"{path}\"", "text/html");

    [Fact]
    public async Task A_sitemap_lists_the_pages_inside_the_base_url_only()
    {
        var inside = Enumerable.Range(0, 30).Select(i => $"/p{i}").ToArray();
        var outside = Enumerable.Range(0, 10).Select(i => $"https://other.example/p{i}").ToArray();
        _handler.Serve($"{Site}/sitemap.xml", Urlset([.. inside.Select(p => Site + p), .. outside]), contentType: "application/xml");
        foreach (var path in inside)
        {
            ServePage(path);
        }

        await RefreshAsync();

        Assert.Equal(30, Source().ListPages()!.Count);
        Assert.DoesNotContain(RequestedUrls, u => u.StartsWith("https://other.example", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_page_list_in_the_project_file_mirrors_exactly_those_pages_and_never_asks_for_the_sitemap()
    {
        foreach (var path in new[] { "/wiki/A", "/wiki/B", "/wiki/C", "/wiki/D" })
        {
            ServePage(path);
        }

        var definition = _definition with { Pages = ["/wiki/A", "https://web.example/wiki/B#top", "wiki/C"] };
        var result = await RefreshAsync(definition);

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.DoesNotContain($"{Site}/sitemap.xml", RequestedUrls);
        Assert.DoesNotContain($"{Site}/wiki/D", RequestedUrls);
        Assert.Equal(["/wiki/A", "/wiki/B", "/wiki/C"], Source(definition).ListPages()!.Select(p => p.Path));
    }

    [Fact]
    public async Task A_site_larger_than_the_limit_is_cut_and_the_result_says_how_many_were_left_out()
    {
        _options = new SnotraOptions { HtmlPageLimit = 5 };
        var paths = Enumerable.Range(0, 12).Select(i => $"/p{i}").ToArray();
        ServeSitemap(paths);
        foreach (var path in paths)
        {
            ServePage(path);
        }

        var result = await RefreshAsync();

        Assert.Equal(5, Source().ListPages()!.Count);
        Assert.Equal(5, RequestedUrls.Count(u => u.Contains("/p", StringComparison.Ordinal) && !u.EndsWith("sitemap.xml", StringComparison.Ordinal)));
        Assert.Contains("7 page(s) left out by the limit of 5", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_page_is_cached_as_converted_markdown_without_navigation_and_footer()
    {
        ServeSitemap("/guide");
        ServePage("/guide");

        await RefreshAsync();

        Assert.Equal("# guide\n\nAbout guide.\n", _fs.File.ReadAllText($"{Cached}/pages/guide.md"));
        Assert.Equal("# guide\n\nAbout guide.\n", Source().ReadCachedPage("/guide"));
    }

    [Fact]
    public async Task The_home_page_is_a_page_of_its_own()
    {
        ServeSitemap("/");
        ServePage("/", Doc("Home"));

        await RefreshAsync();

        Assert.Equal("/", Assert.Single(Source().ListPages()!).Path);
        Assert.Contains("About Home.", Source().ReadCachedPage("/")!, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_page_title_is_the_converted_first_heading_or_else_the_document_title()
    {
        ServeSitemap("/a", "/b");
        ServePage("/a", SiteFixtures.ReadText("html", "site/page.html"));
        ServePage("/b", SiteFixtures.ReadText("html", "site/untitled.html"));

        await RefreshAsync();

        var pages = Source().ListPages()!;
        Assert.Equal("Guide", pages.Single(p => p.Path == "/a").Title);
        Assert.Equal("Untitled | Example", pages.Single(p => p.Path == "/b").Title);
    }

    [Fact]
    public async Task Search_names_source_page_and_heading_of_a_converted_page()
    {
        ServeSitemap("/a");
        ServePage("/a", SiteFixtures.ReadText("html", "site/page.html"));
        await RefreshAsync();
        var library = new DocumentationLibrary(new ActiveSources([_definition]), Factory());

        var hits = library.Search(library.Sources, SectionSearch.Terms("installing"), 5);

        var hit = Assert.Single(hits);
        Assert.Equal(("web", "/a", "Installing the widget"), (hit.Source, hit.Path, hit.Heading));
    }

    [Fact]
    public async Task Read_page_accepts_a_full_url_inside_the_site()
    {
        ServeSitemap("/docs/a");
        ServePage("/docs/a", SiteFixtures.ReadText("html", "site/page.html"));
        await RefreshAsync();
        var library = new DocumentationLibrary(new ActiveSources([_definition]), Factory());

        var location = library.Locate("web", "https://web.example/docs/a?x=1");
        var read = await library.PageTextAsync(location.Source!, location.Path, Ct);

        Assert.Contains("Run the installer.", read.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task One_level_of_sitemap_index_is_followed()
    {
        _handler.Serve(
            $"{Site}/sitemap.xml",
            $"""<sitemapindex xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><sitemap><loc>{Site}/sm-docs.xml</loc></sitemap><sitemap><loc>{Site}/sm-blog.xml</loc></sitemap></sitemapindex>""",
            contentType: "application/xml");
        _handler.Serve($"{Site}/sm-docs.xml", Urlset($"{Site}/docs/a"), contentType: "application/xml");
        _handler.Serve($"{Site}/sm-blog.xml", Urlset($"{Site}/blog/b"), contentType: "application/xml");
        ServePage("/docs/a");
        ServePage("/blog/b");

        await RefreshAsync();

        Assert.Equal(["/docs/a", "/blog/b"], Source().ListPages()!.Select(p => p.Path));
    }

    [Fact]
    public async Task Robots_txt_sitemap_lines_are_used_when_sitemap_xml_is_missing()
    {
        _handler.Serve($"{Site}/robots.txt", $"User-agent: *\nSitemap: {Site}/maps/main.xml\n");
        _handler.Serve($"{Site}/maps/main.xml", Urlset($"{Site}/a"), contentType: "application/xml");
        ServePage("/a");

        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal("/a", Assert.Single(Source().ListPages()!).Path);
    }

    [Fact]
    public async Task Without_any_sitemap_the_refresh_fails_and_marks_the_index_as_missing()
    {
        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.True(result.IndexMissing);
    }

    [Fact]
    public async Task Pages_that_robots_txt_disallows_for_snotra_are_skipped_and_counted()
    {
        _handler.Serve($"{Site}/robots.txt", SiteFixtures.ReadText("html", "site/robots.txt"));
        ServeSitemap("/public", "/private/x", "/secret/y", "/secret/open");
        foreach (var path in new[] { "/public", "/private/x", "/secret/y", "/secret/open" })
        {
            ServePage(path);
        }

        var result = await RefreshAsync();

        Assert.DoesNotContain($"{Site}/secret/y", RequestedUrls);
        Assert.Contains($"{Site}/private/x", RequestedUrls);
        Assert.Contains($"{Site}/secret/open", RequestedUrls);
        Assert.Contains("1 page(s) skipped by robots.txt", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pages_that_robots_txt_disallows_for_every_agent_are_skipped_when_snotra_has_no_group()
    {
        _handler.Serve($"{Site}/robots.txt", "User-agent: *\nDisallow: /private/\n");
        ServeSitemap("/public", "/private/x");
        ServePage("/public");
        ServePage("/private/x");

        var result = await RefreshAsync();

        Assert.DoesNotContain($"{Site}/private/x", RequestedUrls);
        Assert.Contains("1 page(s) skipped by robots.txt", result.Reason, StringComparison.Ordinal);
        Assert.Equal("/public", Assert.Single(Source().ListPages()!).Path);
    }

    [Fact]
    public async Task A_response_that_is_not_html_is_skipped_counted_and_not_cached()
    {
        ServeSitemap("/doc", "/files/manual.pdf");
        ServePage("/doc");
        _handler.Serve($"{Site}/files/manual.pdf", "%PDF-1.7", contentType: "application/pdf");

        var result = await RefreshAsync();

        Assert.Contains("1 page(s) skipped because they are not html", result.Reason, StringComparison.Ordinal);
        Assert.False(_fs.File.Exists($"{Cached}/pages/files/manual.pdf.md"));
        Assert.Equal("/doc", Assert.Single(Source().ListPages()!).Path);
    }

    [Fact]
    public async Task A_second_refresh_inside_the_freshness_window_sends_no_request()
    {
        ServeSitemap("/a");
        ServePage("/a");
        await RefreshAsync();
        _handler.Clear();

        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task After_the_window_pages_and_sitemap_are_revalidated_with_their_etag_and_the_cache_stays_markdown()
    {
        ServeSitemap("/a");
        ServePage("/a");
        await RefreshAsync();
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(30));

        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Contains(_handler.Requests, r => r.Url == $"{Site}/a" && r.IfNoneMatch == "\"/a\"");
        Assert.Contains(_handler.Requests, r => r.Url == $"{Site}/sitemap.xml" && r.IfNoneMatch == "\"sm\"");
        Assert.Equal("# a\n\nAbout a.\n", Source().ReadCachedPage("/a"));
    }

    [Fact]
    public async Task Pages_are_requested_as_html()
    {
        ServeSitemap("/a");
        ServePage("/a");

        await RefreshAsync();

        Assert.Contains(_handler.Requests, r => r.Url == $"{Site}/a" && r.Accept == "text/html");
    }

    [Fact]
    public async Task Page_paths_with_characters_windows_forbids_in_file_names_are_cached()
    {
        ServeSitemap("/wiki/Category:Actors");
        ServePage("/wiki/Category:Actors");

        await RefreshAsync();

        Assert.NotNull(Source().ReadCachedPage("/wiki/Category:Actors"));
        Assert.Equal("/wiki/Category:Actors", Assert.Single(Source().ListPages()!).Path);
    }

    [Fact]
    public void Nothing_is_listed_before_the_first_refresh()
    {
        Assert.Null(Source().ListPages());
        Assert.Null(Source(_definition with { Pages = ["/a"] }).ListPages());
    }
}
