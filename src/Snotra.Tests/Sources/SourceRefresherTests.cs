using System.IO.Abstractions.TestingHelpers;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Time.Testing;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class SourceRefresherTests
{
    private const string CacheRoot = "C:/cache";
    private const string RichBase = "https://rich.example";
    private const string PlainBase = "https://plain.example";
    private static readonly SourceDefinition _rich = new("rich", new Uri(RichBase));
    private static readonly SourceDefinition _plain = new("plain", new Uri(PlainBase));

    private readonly MockFileSystem _fs = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly StubHttpMessageHandler _handler = new();
    private readonly ListLogger<ConditionalFetcher> _logger = new();
    private readonly SourceStore _store;
    private readonly SourceRefresher _refresher;

    public SourceRefresherTests()
    {
        _store = new SourceStore(_fs, CacheRoot);
        _refresher = Refreshers.Create(new HttpClient(_handler), _store, _time, _logger);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Snotra.Sources.Kinds.Llms.LlmsSource Llms(SourceDefinition source) => TestSources.Llms(_store, source);

    private string Read(string host, string relativePath) =>
        _fs.File.ReadAllText($"{CacheRoot}/sources/{host}/{relativePath}");

    private bool Exists(string host, string relativePath) =>
        _fs.File.Exists($"{CacheRoot}/sources/{host}/{relativePath}");

    private SourceMetadata ReadMetadata(string host) =>
        JsonSerializer.Deserialize(Read(host, "meta.json"), SnotraJsonContext.Default.SourceMetadata)!;

    private async Task<SourceRefreshResult> RefreshRichAsync() =>
        Assert.Single(await _refresher.RefreshAsync([_rich], Ct));

    [Fact]
    public async Task First_fetch_stores_index_and_full_text_with_etags_and_fetch_time()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal(SiteFixtures.ReadText("rich", "llms.txt"), Read("rich.example", "llms.txt"));
        Assert.Equal(SiteFixtures.ReadText("rich", "llms-full.txt"), Read("rich.example", "llms-full.txt"));
        var files = ReadMetadata("rich.example").Files;
        Assert.NotNull(files);
        Assert.Equal(new FileMetadata(SiteFixtures.Etag("llms.txt"), _time.GetUtcNow()), files["llms.txt"]);
        Assert.Equal(new FileMetadata(SiteFixtures.Etag("llms-full.txt"), _time.GetUtcNow()), files["llms-full.txt"]);
        Assert.Equal(_time.GetUtcNow(), Llms(_rich).GetLastFetched());
    }


    [Fact]
    public async Task Per_page_markdown_that_the_site_serves_is_cached_and_returned_as_the_page()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);

        await RefreshRichAsync();

        Assert.Equal(SiteFixtures.ReadText("rich", "pages/akka/streams.md"), Read("rich.example", "pages/akka/streams.md"));
        Assert.Equal(
            SiteFixtures.ReadText("rich", "pages/csharp/type-design.md").TrimEnd(),
            Llms(_rich).ReadCachedPage("/csharp/type-design.md"));
        Assert.Equal(SiteFixtures.Etag("pages/akka/streams.md"), ReadMetadata("rich.example").Files?["pages/akka/streams.md"].ETag);
    }

    [Fact]
    public async Task Page_that_returns_404_is_not_cached_and_is_read_from_the_full_text()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.False(Exists("rich.example", "pages/terp/usage.md"));
        Assert.Equal("# Terp Usage\n\nUse Terp before hand-rolling hosting.", Llms(_rich).ReadCachedPage("/terp/usage.md"));
        Assert.True(ReadMetadata("rich.example").Files?["pages/terp/usage.md"].NotFound);
    }

    [Fact]
    public async Task Only_site_relative_markdown_links_are_requested()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);

        await RefreshRichAsync();

        Assert.DoesNotContain(_handler.Requests, r => r.Url.Contains("elsewhere.example", StringComparison.Ordinal));
        Assert.Equal(
            [
                "https://rich.example/akka/streams.md",
                "https://rich.example/csharp/coding-standards.md",
                "https://rich.example/csharp/type-design.md",
                "https://rich.example/llms-full.txt",
                "https://rich.example/llms.txt",
                "https://rich.example/terp/usage.md"
            ],
            _handler.Requests.Select(r => r.Url).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Fresh_cache_makes_no_http_request()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        await RefreshRichAsync();
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(2));

        var result = await RefreshRichAsync();

        Assert.Empty(_handler.Requests);
        Assert.Equal(new SourceRefreshResult(_rich, RefreshOutcome.Unchanged, "cache is fresh"), result);
    }

    [Fact]
    public async Task Stale_cache_sends_the_stored_etag_and_keeps_the_file_on_304_updating_only_the_fetch_time()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        await RefreshRichAsync();
        var firstFetch = _time.GetUtcNow();
        _handler.Clear();
        _time.Advance(TimeSpan.FromHours(30));

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        var indexRequest = Assert.Single(_handler.Requests, r => r.Url == "https://rich.example/llms.txt");
        Assert.Equal(SiteFixtures.Etag("llms.txt"), indexRequest.IfNoneMatch);
        Assert.Equal(SiteFixtures.ReadText("rich", "llms.txt"), Read("rich.example", "llms.txt"));
        var entry = ReadMetadata("rich.example").Files?["llms.txt"];
        Assert.Equal(new FileMetadata(SiteFixtures.Etag("llms.txt"), firstFetch + TimeSpan.FromHours(30)), entry);
    }

    [Fact]
    public async Task Stale_cache_replaces_file_and_metadata_when_the_server_answers_200_with_a_new_etag()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        await RefreshRichAsync();
        _handler.Serve("https://rich.example/llms.txt", "# Rich Docs v2\n", "\"llms.txt-v2\"");
        _time.Advance(TimeSpan.FromHours(30));

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal("# Rich Docs v2\n", Read("rich.example", "llms.txt"));
        var entry = ReadMetadata("rich.example").Files?["llms.txt"];
        Assert.Equal(new FileMetadata("\"llms.txt-v2\"", _time.GetUtcNow()), entry);
    }

    [Fact]
    public async Task Network_failure_with_a_cached_copy_keeps_the_copy_and_logs_the_failure()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        await RefreshRichAsync();
        var firstFetch = _time.GetUtcNow();
        _handler.UnreachableEverywhere();
        _time.Advance(TimeSpan.FromHours(30));

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Unchanged, result.Outcome);
        Assert.Equal("kept the cached copy: connection refused", result.Reason);
        Assert.Equal(SiteFixtures.ReadText("rich", "llms.txt"), _store.ReadFile(_rich, "llms.txt"));
        Assert.Equal(firstFetch, Llms(_rich).GetLastFetched());
        Assert.Contains("Could not fetch llms.txt of source rich, keeping any cached copy: connection refused", _logger.Messages);
    }

    [Fact]
    public async Task Network_failure_without_a_cached_copy_fails_with_a_reason()
    {
        _handler.UnreachableEverywhere();

        var result = await RefreshRichAsync();

        Assert.Equal(new SourceRefreshResult(_rich, RefreshOutcome.Failed, "connection refused"), result);
        Assert.False(Exists("rich.example", "meta.json"));
    }

    [Fact]
    public async Task Missing_index_without_a_cached_copy_fails_with_the_status()
    {
        var result = Assert.Single(await _refresher.RefreshAsync([_rich with { Kind = SourceKind.Llms }], Ct));

        Assert.Equal(RefreshOutcome.Failed, result.Outcome);
        Assert.Equal("404 Not Found for https://rich.example/llms.txt", result.Reason);
    }

    [Fact]
    public async Task Server_error_for_a_page_keeps_the_rest_of_the_source_usable()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        _handler.Status("https://rich.example/akka/streams.md", HttpStatusCode.InternalServerError);

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.False(Exists("rich.example", "pages/akka/streams.md"));
        Assert.False(ReadMetadata("rich.example").Files?.ContainsKey("pages/akka/streams.md"));
        Assert.Equal("# Streams\n\nPrefer bounded buffers.", Llms(_rich).ReadCachedPage("/akka/streams.md"));
    }

    [Fact]
    public async Task Refresh_returns_one_result_per_source_and_a_failure_does_not_stop_the_others()
    {
        SiteFixtures.Serve(_handler, "plain", PlainBase);

        var results = await _refresher.RefreshAsync([_rich, _plain], Ct);

        Assert.Equal(2, results.Count);
        Assert.Equal(RefreshOutcome.Failed, results[0].Outcome);
        Assert.Equal(_rich, results[0].Source);
        Assert.Equal(RefreshOutcome.Fetched, results[1].Outcome);
        Assert.Equal(_plain, results[1].Source);
    }

    [Fact]
    public async Task Cancelled_refresh_throws_instead_of_reporting_a_failure()
    {
        SiteFixtures.Serve(_handler, "rich", RichBase);
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _refresher.RefreshAsync([_rich], cancelled.Token));
    }

    [Fact]
    public async Task Pages_linked_outside_list_items_are_mirrored_too()
    {
        _handler.Serve("https://rich.example/llms.txt", "# Site\n\nStart at [Intro](/intro.md).\n\n- [Listed](/listed.md)\n", "\"i1\"");
        _handler.Serve("https://rich.example/intro.md", "# Intro\n\nHello.", "\"p1\"");
        _handler.Serve("https://rich.example/listed.md", "# Listed\n\nBody.", "\"p2\"");

        var result = await RefreshRichAsync();

        Assert.Equal(RefreshOutcome.Fetched, result.Outcome);
        Assert.Equal("# Intro\n\nHello.", Read("rich.example", "pages/intro.md"));
        Assert.Equal("# Listed\n\nBody.", Read("rich.example", "pages/listed.md"));
    }
}
