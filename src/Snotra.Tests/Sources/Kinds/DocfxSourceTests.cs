using System.IO.Abstractions.TestingHelpers;
using Microsoft.Extensions.Time.Testing;
using Snotra.Configuration;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Sources.Kinds.Docfx;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources.Kinds;

public sealed class DocfxSourceTests
{
    private const string CacheRoot = "C:/cache";
    private const string Site = "https://docs.example";
    private const string Markdown = "https://raw.example/docs";

    private static readonly SourceDefinition _definition = new("akka", new Uri(Site), SourceKind.Docfx, new Uri(Markdown));

    private readonly MockFileSystem _fs = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly StubHttpMessageHandler _handler = new();
    private readonly ListLogger<DocfxSource> _logger = new();
    private readonly SourceStore _store;
    private readonly DocSourceFactory _factory;

    public DocfxSourceTests()
    {
        _store = new SourceStore(_fs, CacheRoot);
        var fetcher = KindFactories.Fetcher(new HttpClient(_handler), _store, _time);
        _factory = KindFactories.Factory(_store, fetcher, _logger);
        ServeSite();
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private IDocSource Source(SourceDefinition? definition = null) => _factory.Create(definition ?? _definition);

    private string[] RequestedUrls => [.. _handler.Requests.Select(r => r.Url)];

    private static string Fixture(string path) => SiteFixtures.ReadText("docfx", path);

    private void ServeSite()
    {
        _handler.Serve($"{Site}/toc.json", Fixture("site/toc.json"), "\"root\"", "application/json");
        _handler.Serve($"{Site}/articles/toc.json", Fixture("site/articles/toc.json"), "\"articles\"", "application/json");
        _handler.Serve($"{Site}/api/toc.json", Fixture("site/api/toc.json"), "\"api\"", "application/json");
        foreach (var page in new[] { "articles/intro/what-is-akka", "articles/actors/receive-actor-api", "articles/streams/basics" })
        {
            _handler.Serve($"{Markdown}/{page}.md", Fixture($"markdown/{page}.md"), $"\"{page}\"", "text/plain");
        }
    }

    private async Task<SourceRefreshResult> RefreshAsync(IDocSource? source = null) =>
        await (source ?? Source()).RefreshAsync(Ct);

    [Fact]
    public async Task Nested_table_of_contents_lists_pages_under_the_names_of_the_hierarchy()
    {
        await RefreshAsync();

        var pages = Source().ListPages();

        Assert.NotNull(pages);
        Assert.Contains(new PageEntry("What is Akka.NET?", "/articles/intro/what-is-akka.html", null, "Introduction"), pages);
        Assert.Contains(new PageEntry("Tutorial Overview", "/articles/intro/getting-started/tutorial-overview.html", null, "Introduction / Getting Started"), pages);
        Assert.Contains(new PageEntry("Basics", "/articles/streams/basics.html", null, "Streams"), pages);
    }

    [Fact]
    public async Task Items_without_href_absolute_outside_or_generated_from_code_are_not_listed()
    {
        await RefreshAsync();

        var paths = Source().ListPages()!.Select(p => p.Path).ToList();

        Assert.DoesNotContain(paths, p => p.Contains("discord", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(paths, p => p.Contains("discussions", StringComparison.Ordinal));
        Assert.DoesNotContain(paths, p => p.Contains("outside", StringComparison.Ordinal));
        Assert.DoesNotContain(paths, p => p.StartsWith("/api/Akka", StringComparison.Ordinal));
        Assert.DoesNotContain(Source().ListPages()!, p => p.Title == "Empty");
        Assert.Contains("/api/index.html", paths);
        Assert.Equal(paths.Count, paths.Distinct().Count());
    }

    [Fact]
    public async Task A_cycle_of_tables_of_contents_is_followed_once()
    {
        await RefreshAsync();

        Assert.Equal(1, RequestedUrls.Count(u => u == $"{Site}/toc.json"));
        Assert.Equal(1, RequestedUrls.Count(u => u == $"{Site}/articles/toc.json"));
    }

    [Fact]
    public async Task A_chain_of_tables_of_contents_is_cut_at_a_depth_cap()
    {
        for (var i = 0; i < 20; i++)
        {
            var directory = string.Concat(Enumerable.Range(0, i).Select(n => $"d{n}/"));
            _handler.Serve($"{Site}/{directory}toc.json", $$"""{"items":[{"name":"Level {{i}}","tocHref":"d{{i}}/toc.html"}]}""", contentType: "application/json");
        }

        var result = await RefreshAsync(Source(new SourceDefinition("chain", new Uri(Site), SourceKind.Docfx, new Uri(Markdown))));

        Assert.NotEqual(RefreshOutcome.Failed, result.Outcome);
        Assert.True(RequestedUrls.Count(u => u.EndsWith("/toc.json", StringComparison.Ordinal)) <= 12);
    }

    [Fact]
    public async Task Pages_are_fetched_from_the_markdown_base_with_the_html_extension_replaced()
    {
        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Contains($"{Markdown}/articles/streams/basics.md", RequestedUrls);
        Assert.Equal(Fixture("markdown/articles/streams/basics.md"), _fs.File.ReadAllText($"{CacheRoot}/sources/docs.example/pages/articles/streams/basics.md"));
    }

    [Fact]
    public async Task A_page_without_a_markdown_source_is_skipped_logged_and_the_refresh_continues()
    {
        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.False(_fs.File.Exists($"{CacheRoot}/sources/docs.example/pages/articles/actors/missing.md"));
        Assert.Contains(_logger.Messages, m => m.Contains("/articles/actors/missing.md", StringComparison.Ordinal));
        Assert.NotNull(Source().ReadCachedPage("/articles/streams/basics.html"));
    }

    private static string HtmlPage(string heading) =>
        $"<html><head><title>{heading}</title></head><body><nav>menu</nav><main><h1>{heading}</h1><p>Text of {heading}.</p></main></body></html>";

    private void ServeHtmlPages()
    {
        foreach (var page in new[] { "articles/intro/what-is-akka", "articles/intro/getting-started/tutorial-overview", "articles/actors/receive-actor-api", "articles/streams/basics", "api/index" })
        {
            _handler.Serve($"{Site}/{page}.html", HtmlPage(page), $"\"{page}\"", "text/html");
        }
    }

    [Fact]
    public async Task Without_a_markdown_base_the_pages_are_fetched_as_html_and_cached_as_markdown()
    {
        ServeHtmlPages();

        var result = await RefreshAsync(Source(_definition with { Markdown = null }));

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Contains($"{Site}/articles/streams/basics.html", RequestedUrls);
        Assert.DoesNotContain(RequestedUrls, u => u.StartsWith(Markdown, StringComparison.Ordinal));
        var cached = _fs.File.ReadAllText($"{CacheRoot}/sources/docs.example/pages/articles/streams/basics.md");
        Assert.Equal("# articles/streams/basics\n\nText of articles/streams/basics.\n", cached);
        Assert.DoesNotContain("menu", cached, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Converted_docfx_pages_are_listed_read_and_searchable()
    {
        ServeHtmlPages();
        var definition = _definition with { Markdown = null };
        await RefreshAsync(Source(definition));
        var library = new DocumentationLibrary(new ActiveSources([definition]), _factory);

        var pages = library.Pages(library.Sources[0])!;
        var hits = library.Search(library.Sources, SectionSearch.Terms("basics"), 5);

        Assert.Contains(pages, p => p.Path == "/articles/streams/basics.html");
        Assert.DoesNotContain(pages, p => p.Path == "/articles/actors/missing.html");
        Assert.Contains(hits, h => h.Path == "/articles/streams/basics.html");
        Assert.StartsWith("# articles/streams/basics", library.Sources[0].ReadCachedPage("/articles/streams/basics.html"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Without_a_markdown_base_the_html_page_limit_holds_and_the_result_says_how_many_were_left_out()
    {
        ServeHtmlPages();
        var options = new SnotraOptions { HtmlPageLimit = 2 };
        var factory = KindFactories.Factory(_store, KindFactories.Fetcher(new HttpClient(_handler), _store, _time, options), _logger, options);

        var result = await factory.Create(_definition with { Markdown = null }).RefreshAsync(Ct);

        var cached = _fs.AllFiles.Count(f => f.Replace((char)92, (char)47).Contains("/pages/", StringComparison.Ordinal) && f.EndsWith(".md", StringComparison.Ordinal));
        Assert.Equal(2, cached);
        Assert.Contains("4 page(s) left out by the limit of 2", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Without_a_markdown_base_robots_txt_disallowed_pages_are_skipped_and_counted()
    {
        ServeHtmlPages();
        _handler.Serve($"{Site}/robots.txt", "User-agent: *\nDisallow: /articles/streams/\n");

        var result = await RefreshAsync(Source(_definition with { Markdown = null }));

        Assert.DoesNotContain($"{Site}/articles/streams/basics.html", RequestedUrls);
        Assert.Contains("1 page(s) skipped by robots.txt", result.Reason, StringComparison.Ordinal);
    }


    [Fact]
    public async Task A_missing_root_table_of_contents_fails_the_refresh()
    {
        var result = await RefreshAsync(Source(new SourceDefinition("none", new Uri("https://other.example"), SourceKind.Docfx, new Uri(Markdown))));

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Contains("https://other.example/toc.json", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pages_are_served_without_front_matter_and_with_docfx_syntax_made_readable()
    {
        await RefreshAsync();
        var source = Source();

        var actors = source.ReadCachedPage("/articles/actors/receive-actor-api.html")!;
        var streams = source.ReadCachedPage("/articles/streams/basics.md")!;

        Assert.StartsWith("# ReceiveActor API", actors, StringComparison.Ordinal);
        Assert.DoesNotContain("uid:", actors, StringComparison.Ordinal);
        Assert.Contains("> **Note**", actors, StringComparison.Ordinal);
        Assert.DoesNotContain("[!NOTE]", actors, StringComparison.Ordinal);
        Assert.DoesNotContain("xref:", actors, StringComparison.Ordinal);
        Assert.Contains("Code sample (csharp): ../../../src/core/Akka.Docs.Tests/Streams/BasicsSpec.cs?name=Source", streams, StringComparison.Ordinal);
        Assert.Contains("See Akka.Actor.IActorRef and Akka.Streams.Dsl.Source`1.", streams, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_second_refresh_inside_the_freshness_window_sends_no_request()
    {
        await RefreshAsync();
        _handler.Clear();

        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task After_the_window_pages_are_revalidated_with_their_etag()
    {
        await RefreshAsync();
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(30));

        var result = await RefreshAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Contains(_handler.Requests, r => r.Url == $"{Markdown}/articles/streams/basics.md" && r.IfNoneMatch == "\"articles/streams/basics\"");
    }

    [Fact]
    public async Task Search_finds_a_heading_of_a_mirrored_page_and_names_source_path_and_heading()
    {
        await RefreshAsync();
        var library = new DocumentationLibrary(new ActiveSources([_definition]), _factory);

        var hits = library.Search(library.Sources, SectionSearch.Terms("creating"), 5);

        var hit = Assert.Single(hits, h => h.Heading == "Creating Actors");
        Assert.Equal("akka", hit.Source);
        Assert.Equal("/articles/actors/receive-actor-api.html", hit.Path);
    }

    [Fact]
    public async Task Read_page_through_a_full_url_inside_the_site_reads_the_mirrored_page()
    {
        await RefreshAsync();
        var library = new DocumentationLibrary(new ActiveSources([_definition]), _factory);

        var location = library.Locate("akka", "https://docs.example/articles/streams/basics.html#core");
        var read = await library.PageTextAsync(location.Source!, location.Path, Ct);

        Assert.Equal("/articles/streams/basics.html", location.Path);
        Assert.Contains("Core Concepts", read.Text, StringComparison.Ordinal);
    }

    private const string Sample = "class Sample\n{\n    #region run\n    void Run() { }\n    #endregion\n}";

    private void ServeBasicsWithIncludes(string includes) =>
        _handler.Serve($"{Markdown}/articles/streams/basics.md", $"# Basics\n\n{includes}", "\"with-includes\"", "text/plain");

    [Fact]
    public async Task Code_a_page_includes_is_mirrored_from_beside_the_markdown_sources_and_shown_in_the_page()
    {
        ServeBasicsWithIncludes("[!code-csharp[Main](../../../src/Docs/Sample.cs?name=run)]\n\n[!code[](../../conf/reference.conf)]");
        _handler.Serve("https://raw.example/src/Docs/Sample.cs", Sample, "\"sample\"", "text/plain");
        _handler.Serve($"{Markdown}/conf/reference.conf", "akka.test.timefactor = 1.0\n", "\"conf\"", "text/plain");

        await RefreshAsync();

        Assert.Equal(
            "# Basics\n\n```csharp\nvoid Run() { }\n```\n\n```hocon\nakka.test.timefactor = 1.0\n```",
            Source().ReadCachedPage("/articles/streams/basics.html"));
        Assert.Equal(1, RequestedUrls.Count(u => u == "https://raw.example/src/Docs/Sample.cs"));
        Assert.True(_fs.FileExists($"{CacheRoot}/sources/docs.example/includes/src/Docs/Sample.cs"));
    }

    [Fact]
    public async Task A_setting_that_stands_only_in_an_included_file_is_found_by_search_with_its_line_as_excerpt()
    {
        ServeBasicsWithIncludes("[!code[](../../conf/reference.conf)]");
        _handler.Serve($"{Markdown}/conf/reference.conf", "akka.test.zebrafactor = 7\n", "\"conf\"", "text/plain");
        await RefreshAsync();
        var library = new DocumentationLibrary(new ActiveSources([_definition]), _factory);

        var hit = Assert.Single(library.Search(library.Sources, SectionSearch.Terms("zebrafactor"), 5));

        Assert.Equal("/articles/streams/basics.html", hit.Path);
        Assert.Equal("akka.test.zebrafactor = 7", hit.Excerpt);
    }

    [Fact]
    public async Task A_file_included_by_two_pages_is_fetched_once()
    {
        ServeBasicsWithIncludes("[!code-csharp[Main](../../../src/Docs/Sample.cs?name=run)]");
        _handler.Serve($"{Markdown}/articles/intro/what-is-akka.md", "# Intro\n\n[!code-csharp[Main](../../../src/Docs/Sample.cs?name=run)]", "\"intro\"", "text/plain");
        _handler.Serve("https://raw.example/src/Docs/Sample.cs", Sample, "\"sample\"", "text/plain");

        await RefreshAsync();

        Assert.Equal(1, RequestedUrls.Count(u => u == "https://raw.example/src/Docs/Sample.cs"));
    }

    [Fact]
    public async Task An_included_file_that_is_missing_or_on_another_host_leaves_a_reference_in_the_page()
    {
        ServeBasicsWithIncludes("[!code-csharp[Main](../../../src/Docs/Gone.cs?name=run)]\n\n[!code[](https://other.example/secret.conf)]");
        _handler.Serve("https://other.example/secret.conf", "secret = 1", "\"secret\"", "text/plain");

        await RefreshAsync();

        Assert.Equal(
            "# Basics\n\nCode sample (csharp): ../../../src/Docs/Gone.cs?name=run\n\nCode sample: https://other.example/secret.conf",
            Source().ReadCachedPage("/articles/streams/basics.html"));
        Assert.DoesNotContain(RequestedUrls, u => u.StartsWith("https://other.example", StringComparison.Ordinal));
    }
}
