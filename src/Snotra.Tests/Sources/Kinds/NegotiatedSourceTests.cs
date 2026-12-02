using System.IO.Abstractions.TestingHelpers;
using System.Net;
using Microsoft.Extensions.Time.Testing;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;
using Snotra.Tools;

namespace Snotra.Tests.Sources.Kinds;

public sealed class NegotiatedSourceTests
{
    private const string CacheRoot = "C:/cache";
    private const string Base = "https://learn.example/en-us/dotnet";
    private const string IndexUrl = "https://learn.example/en-us/dotnet/fundamentals/toc.json";
    private const string PageUrl = "https://learn.example/en-us/dotnet/core/get-started";

    private static readonly SourceDefinition _withIndex = new("dotnet", new Uri(Base), SourceKind.Negotiated, Index: new Uri(IndexUrl));
    private static readonly SourceDefinition _withoutIndex = new("dotnet", new Uri(Base), SourceKind.Negotiated);

    private readonly MockFileSystem _fs = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly StubHttpMessageHandler _handler = new();
    private readonly SourceStore _store;
    private readonly DocSourceFactory _factory;

    public NegotiatedSourceTests()
    {
        _store = new SourceStore(_fs, CacheRoot);
        _factory = KindFactories.Factory(_store, KindFactories.Fetcher(new HttpClient(_handler), _store, _time));
        _handler.ServeNegotiated(PageUrl, Fixture("page.md"), "<html>page</html>", "\"v1\"");
        _handler.Serve(IndexUrl, Fixture("toc.json"), "\"toc\"", "application/json");
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Fixture(string name) => SiteFixtures.ReadText("negotiated", name);

    private IDocSource Source(SourceDefinition definition) => _factory.Create(definition);

    private DocumentationLibrary Library(params SourceDefinition[] sources) => new(new ActiveSources(sources), _factory);

    [Fact]
    public async Task First_read_sends_one_request_for_markdown_and_caches_the_page()
    {
        var read = await Source(_withoutIndex).ReadPageAsync("/core/get-started", Ct);

        Assert.StartsWith("# ", read.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("canonicalUrl", read.Text, StringComparison.Ordinal);
        var request = Assert.Single(_handler.Requests);
        Assert.Equal((PageUrl, "text/markdown"), (request.Url, request.Accept));
        Assert.Equal(Fixture("page.md"), _fs.File.ReadAllText($"{CacheRoot}/sources/learn.example/pages/core/get-started.md"));
        Assert.NotNull(Source(_withoutIndex).ReadCachedPage("/core/get-started"));
    }

    [Fact]
    public async Task Second_read_inside_the_freshness_window_sends_no_request()
    {
        var source = Source(_withoutIndex);
        await source.ReadPageAsync("/core/get-started", Ct);
        _handler.Clear();

        var read = await source.ReadPageAsync("/core/get-started", Ct);

        Assert.NotNull(read.Text);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task After_the_window_the_page_is_revalidated_with_its_etag_and_kept_when_not_modified()
    {
        var source = Source(_withoutIndex);
        await source.ReadPageAsync("/core/get-started", Ct);
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(30));

        var read = await source.ReadPageAsync("/core/get-started", Ct);

        Assert.NotNull(read.Text);
        Assert.Equal("\"v1\"", Assert.Single(_handler.Requests).IfNoneMatch);
    }

    [Fact]
    public async Task A_server_that_answers_html_says_the_page_is_not_available_as_markdown_and_caches_nothing()
    {
        _handler.Serve("https://learn.example/en-us/dotnet/plain", "<html></html>", contentType: "text/html");

        var read = await Source(_withoutIndex).ReadPageAsync("/plain", Ct);

        Assert.Null(read.Text);
        Assert.Contains("not available as markdown", read.Problem, StringComparison.Ordinal);
        Assert.False(_fs.File.Exists($"{CacheRoot}/sources/learn.example/pages/plain.md"));
    }

    [Fact]
    public async Task A_page_that_does_not_exist_reports_the_status()
    {
        var read = await Source(_withoutIndex).ReadPageAsync("/nope", Ct);

        Assert.Null(read.Text);
        Assert.Contains("404", read.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_failed_refetch_serves_the_cached_copy()
    {
        var source = Source(_withoutIndex);
        await source.ReadPageAsync("/core/get-started", Ct);
        _time.Advance(TimeSpan.FromHours(30));
        _handler.Status(PageUrl, HttpStatusCode.InternalServerError);

        var read = await source.ReadPageAsync("/core/get-started", Ct);

        Assert.NotNull(read.Text);
    }

    [Fact]
    public async Task A_page_and_the_pages_below_it_can_both_be_cached()
    {
        _handler.ServeNegotiated($"{PageUrl}/sub", "# Sub", "<html/>");
        var source = Source(_withoutIndex);

        await source.ReadPageAsync("/core/get-started", Ct);
        var sub = await source.ReadPageAsync("/core/get-started/sub", Ct);

        Assert.Equal("# Sub", sub.Text);
        Assert.NotNull(source.ReadCachedPage("/core/get-started"));
    }

    [Fact]
    public async Task Refresh_without_an_index_fetches_nothing_and_leaves_the_result_unchanged()
    {
        var result = await Source(_withoutIndex).RefreshAsync(Ct);

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task Refresh_with_an_index_fetches_only_the_index_never_a_page()
    {
        var result = await Source(_withIndex).RefreshAsync(Ct);

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal([IndexUrl], _handler.Requests.Select(r => r.Url));
    }

    [Fact]
    public async Task The_index_lists_pages_with_the_titles_of_their_parents_as_section()
    {
        await Source(_withIndex).RefreshAsync(Ct);

        var pages = Source(_withIndex).ListPages();

        Assert.NotNull(pages);
        Assert.Contains(new PageEntry("Hello World", "/core/get-started", null, "Get started"), pages);
        Assert.Contains(new PageEntry("Overview", "/core/install/", null, "Get started / Install"), pages);
        Assert.Contains(new PageEntry("Install on Windows", "/core/install/windows", null, "Get started / Install"), pages);
        Assert.Contains(new PageEntry("Linux", "/core/install/linux", null, "Get started / Install"), pages);
        Assert.Contains(new PageEntry(".NET fundamentals documentation", "/fundamentals/", null, null), pages);
        Assert.DoesNotContain(pages, p => p.Title.Contains("Live TV", StringComparison.Ordinal) || p.Title.Contains("Elsewhere", StringComparison.Ordinal));
    }

    [Fact]
    public void Without_an_index_the_source_has_no_page_list_and_says_pages_are_read_by_url()
    {
        var source = Source(_withoutIndex);

        Assert.False(source.HasIndex);
        Assert.False(source.IsSearchable);
        Assert.Null(source.ListPages());
        Assert.Contains("no index", new ListPagesTools(Library(_withoutIndex)).ListPages(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_full_url_inside_the_source_reads_that_page()
    {
        var tools = new ReadPageTools(Library(_withoutIndex));

        var result = await tools.ReadPage("dotnet", PageUrl + "?view=net-10.0#top", cancellationToken: Ct);

        Assert.StartsWith("# ", result, StringComparison.Ordinal);
        Assert.Equal(PageUrl, Assert.Single(_handler.Requests).Url);
    }

    [Fact]
    public async Task A_url_outside_every_loaded_source_gives_a_message_and_sends_no_request()
    {
        var tools = new ReadPageTools(Library(_withoutIndex));

        var result = await tools.ReadPage("dotnet", "https://other.example/en-us/dotnet/core/get-started", cancellationToken: Ct);

        Assert.Contains("is not inside any loaded source", result, StringComparison.Ordinal);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task A_url_sharing_only_a_string_prefix_with_the_base_is_outside_the_source()
    {
        var tools = new ReadPageTools(Library(_withoutIndex));

        var result = await tools.ReadPage("dotnet", "https://learn.example/en-us/dotnetcore/x", cancellationToken: Ct);

        Assert.Contains("is not inside any loaded source", result, StringComparison.Ordinal);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task A_url_reads_from_the_source_it_belongs_to_whatever_source_name_is_given()
    {
        var other = new SourceDefinition("other", new Uri("https://other.example"), SourceKind.Negotiated);
        var tools = new ReadPageTools(Library(other, _withoutIndex));

        var result = await tools.ReadPage("other", PageUrl, cancellationToken: Ct);

        Assert.StartsWith("# ", result, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_page_that_cannot_be_read_says_why_in_the_tool_result()
    {
        _handler.Serve("https://learn.example/en-us/dotnet/plain", "<html></html>", contentType: "text/html");
        var tools = new ReadPageTools(Library(_withoutIndex));

        var result = await tools.ReadPage("dotnet", "/plain", cancellationToken: Ct);

        Assert.Contains("not available as markdown", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Search_names_the_on_demand_source_that_was_not_searched()
    {
        var result = new SearchDocsTools(Library(_withoutIndex)).SearchDocs("install");

        Assert.Contains("Not searched: dotnet", result, StringComparison.Ordinal);
    }
}
