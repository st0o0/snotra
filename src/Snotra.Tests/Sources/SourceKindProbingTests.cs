using System.IO.Abstractions.TestingHelpers;
using System.Text.Json;
using Microsoft.Extensions.Time.Testing;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class SourceKindProbingTests
{
    private const string CacheRoot = "C:/cache";
    private static readonly SourceDefinition _rich = new("rich", new Uri("https://rich.example"));
    private static readonly SourceDefinition _site = new("site", new Uri("https://site.example"));

    private readonly MockFileSystem _fs = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly StubHttpMessageHandler _handler = new();
    private readonly SourceRefresher _refresher;

    public SourceKindProbingTests()
    {
        _refresher = Refreshers.Create(new HttpClient(_handler), new SourceStore(_fs, CacheRoot), _time);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<SourceRefreshResult> RefreshAsync(SourceDefinition source) =>
        Assert.Single(await _refresher.RefreshAsync([source], Ct));

    private string[] RequestedUrls => [.. _handler.Requests.Select(r => r.Url)];

    private string? StoredKind(string host)
    {
        using var document = JsonDocument.Parse(_fs.File.ReadAllText($"{CacheRoot}/sources/{host}/meta.json"));
        return document.RootElement.GetProperty("kind").GetString();
    }

    [Fact]
    public async Task Site_with_llms_txt_is_llms_and_no_further_probe_is_sent()
    {
        SiteFixtures.Serve(_handler, "rich", "https://rich.example");

        var result = await RefreshAsync(_rich);

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal("llms", StoredKind("rich.example"));
        Assert.DoesNotContain(RequestedUrls, u => u.EndsWith("toc.json", StringComparison.Ordinal) || u.EndsWith("sitemap.xml", StringComparison.Ordinal));
        Assert.DoesNotContain(_handler.Requests, r => r.Accept == "text/markdown");
    }

    [Fact]
    public async Task Probe_result_is_reused_so_a_later_refresh_sends_no_probe_request()
    {
        SiteFixtures.Serve(_handler, "rich", "https://rich.example");
        await RefreshAsync(_rich);
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(30));

        await RefreshAsync(_rich);

        Assert.NotEmpty(_handler.Requests);
        Assert.All(RequestedUrls, u => Assert.DoesNotContain("toc.json", u, StringComparison.Ordinal));
        Assert.DoesNotContain(_handler.Requests, r => r.Accept == "text/markdown");
    }

    [Fact]
    public async Task Stored_kind_is_used_without_probing()
    {
        _fs.AddFile($"{CacheRoot}/sources/site.example/meta.json", new MockFileData("""{ "kind": "docfx" }"""));

        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Contains("https://site.example/toc.json", result.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain("https://site.example/llms.txt", RequestedUrls);
    }

    [Fact]
    public async Task Docfx_named_in_the_project_file_is_used_without_probing()
    {
        var result = await RefreshAsync(_site with { Kind = SourceKind.Docfx });

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Equal(["https://site.example/toc.json"], RequestedUrls);
    }

    [Fact]
    public async Task Negotiated_named_in_the_project_file_is_used_without_probing_and_refresh_fetches_nothing()
    {
        var result = await RefreshAsync(_site with { Kind = SourceKind.Negotiated });

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task Html_named_in_the_project_file_is_used_without_probing()
    {
        var result = await RefreshAsync(_site with { Kind = SourceKind.Html });

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Contains("no sitemap.xml", result.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain("https://site.example/llms.txt", RequestedUrls);
        Assert.DoesNotContain("https://site.example/toc.json", RequestedUrls);
    }

    [Fact]
    public async Task Docfx_site_is_recognised_from_toc_json_remembered_and_its_pages_are_converted()
    {
        _handler.Serve("https://site.example/toc.json", SiteFixtures.ReadText("probe", "docfx-toc.json"), contentType: "application/json");
        _handler.Serve("https://site.example/index.html", "<html><head><title>Home</title></head><body><p>Hello</p></body></html>", contentType: "text/html");
        _handler.Serve("https://site.example/articles/actors.html", "<html><head><title>Actors</title></head><body><p>Actors</p></body></html>", contentType: "text/html");

        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal(["https://site.example/llms.txt", "https://site.example/toc.json"], RequestedUrls.Take(2));
        Assert.Contains("https://site.example/articles/actors.html", RequestedUrls);
        Assert.Equal("docfx", StoredKind("site.example"));
        Assert.Equal("# Home\n\nHello\n", _fs.File.ReadAllText($"{CacheRoot}/sources/site.example/pages/index.md"));
    }

    [Fact]
    public async Task Toc_json_that_is_not_a_docfx_toc_does_not_count()
    {
        _handler.Serve("https://site.example/toc.json", "<html>spa fallback</html>", contentType: "text/html");

        var result = await RefreshAsync(_site);

        Assert.Contains("not a DocFX table of contents", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Site_that_negotiates_markdown_is_recognised_remembered_and_refresh_fetches_no_page()
    {
        _handler.ServeNegotiated("https://site.example/", "# Home", "<html></html>");

        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Equal("negotiated", StoredKind("site.example"));
        Assert.Contains(_handler.Requests, r => r.Url == "https://site.example/" && r.Accept == "text/markdown");
        Assert.DoesNotContain("https://site.example/sitemap.xml", RequestedUrls);
    }

    [Fact]
    public async Task A_non_404_status_on_llms_txt_is_reported_as_is_and_not_probed_further()
    {
        _handler.Status("https://site.example/llms.txt", System.Net.HttpStatusCode.InternalServerError);

        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Equal("500 Internal Server Error for https://site.example/llms.txt", result.Reason);
        Assert.Equal(["https://site.example/llms.txt"], RequestedUrls);
    }

    [Fact]
    public async Task Plain_website_with_a_sitemap_is_recognised_remembered_and_mirrored_as_html()
    {
        _handler.ServeNegotiated("https://site.example/", "unused", "<html></html>");
        _handler.Serve("https://site.example/", "<html></html>", contentType: "text/html");
        _handler.Serve(
            "https://site.example/sitemap.xml",
            """<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><url><loc>https://site.example/guide</loc></url></urlset>""",
            contentType: "application/xml");
        _handler.Serve("https://site.example/guide", "<html><head><title>Guide</title></head><body><main><p>Words</p></main></body></html>", contentType: "text/html");

        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal("html", StoredKind("site.example"));
        Assert.Equal("# Guide\n\nWords\n", _fs.File.ReadAllText($"{CacheRoot}/sources/site.example/pages/guide.md"));
    }

    [Fact]
    public async Task Nothing_usable_fails_and_names_everything_that_was_tried()
    {
        var result = await RefreshAsync(_site);

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.NotNull(result.Reason);
        Assert.Contains("llms.txt", result.Reason, StringComparison.Ordinal);
        Assert.Contains("https://site.example/toc.json", result.Reason, StringComparison.Ordinal);
        Assert.Contains("Accept: text/markdown", result.Reason, StringComparison.Ordinal);
        Assert.Contains("https://site.example/sitemap.xml", result.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_network_failure_on_llms_txt_is_reported_as_is_and_not_probed_further()
    {
        _handler.UnreachableEverywhere();

        var result = await RefreshAsync(_site);

        Assert.Equal("connection refused", result.Reason);
        Assert.Equal(["https://site.example/llms.txt"], RequestedUrls);
    }
}
