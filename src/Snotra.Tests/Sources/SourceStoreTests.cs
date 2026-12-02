using System.IO.Abstractions.TestingHelpers;
using System.Text.Json;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class SourceStoreTests
{
    private const string CacheRoot = "C:/cache";
    private static readonly SourceDefinition _rich = new("rich", new Uri("https://rich.example"));
    private static readonly SourceDefinition _plain = new("plain", new Uri("https://plain.example"));

    private readonly MockFileSystem _fs = new();

    private SourceStore CreateStore() => new(_fs, CacheRoot);

    private Snotra.Sources.Kinds.Llms.LlmsSource Llms(SourceDefinition source) => TestSources.Llms(CreateStore(), source);

    private void Cache(string host, string relativePath, string content) =>
        _fs.AddFile($"{CacheRoot}/sources/{host}/{relativePath}", new MockFileData(content));

    private void CacheFixture(string site, string host, string relativePath) =>
        Cache(host, relativePath, SiteFixtures.ReadText(site, relativePath));

    [Fact]
    public void Read_methods_return_the_cached_files()
    {
        CacheFixture("rich", "rich.example", "llms.txt");
        CacheFixture("rich", "rich.example", "llms-full.txt");
        var store = CreateStore();

        Assert.Equal(SiteFixtures.ReadText("rich", "llms.txt"), store.ReadFile(_rich, "llms.txt"));
        Assert.Equal(SiteFixtures.ReadText("rich", "llms-full.txt"), store.ReadFile(_rich, "llms-full.txt"));
    }

    [Fact]
    public void Read_methods_return_null_when_nothing_is_cached()
    {
        var store = CreateStore();

        Assert.Null(store.ReadFile(_rich, "llms.txt"));
        Assert.Null(store.ReadFile(_rich, "llms-full.txt"));
        Assert.Null(Llms(_rich).ReadCachedPage("/csharp/type-design.md"));
    }

    [Fact]
    public void ReadPage_returns_the_cached_per_page_markdown_first()
    {
        CacheFixture("rich", "rich.example", "llms-full.txt");
        Cache("rich.example", "pages/akka/streams.md", SiteFixtures.ReadText("rich", "pages/akka/streams.md"));

        var page = Llms(_rich).ReadCachedPage("/akka/streams.md");

        Assert.Equal("# Streams\n\nPrefer bounded buffers (per-page file).", page?.ReplaceLineEndings("\n"));
    }

    [Fact]
    public void ReadPage_cuts_the_page_out_of_the_full_text_by_front_matter()
    {
        CacheFixture("rich", "rich.example", "llms-full.txt");

        var page = Llms(_rich).ReadCachedPage("/csharp/coding-standards.md");

        Assert.Equal("# Coding Standards\n\nUse Allman braces.", page);
    }

    [Fact]
    public void ReadPage_ignores_front_matter_look_alikes_inside_code_fences()
    {
        CacheFixture("rich", "rich.example", "llms-full.txt");

        var page = Llms(_rich).ReadCachedPage("/csharp/type-design.md");

        Assert.Equal("# Type Design\n\nSeal everything.\n\n```text\n---\nurl: /not/a/page.md\n---\n```", page);
    }

    [Fact]
    public void ReadPage_returns_the_last_page_of_the_full_text_to_the_end()
    {
        CacheFixture("rich", "rich.example", "llms-full.txt");

        var page = Llms(_rich).ReadCachedPage("/terp/usage.md");

        Assert.Equal("# Terp Usage\n\nUse Terp before hand-rolling hosting.", page);
    }

    [Fact]
    public void ReadPage_falls_back_to_the_title_heading_when_the_full_text_has_no_front_matter()
    {
        CacheFixture("plain", "plain.example", "llms.txt");
        CacheFixture("plain", "plain.example", "llms-full.txt");

        var page = Llms(_plain).ReadCachedPage("/guide/getting-started.md");

        Assert.Equal(
            "# Getting Started\n\nInstall the tool.\n\n```bash\n# not a heading\nsnotra refresh\n```\n\n## Details\n\nNested heading stays with its page.",
            page);
    }

    [Fact]
    public void ReadPage_title_fallback_stops_at_the_end_of_the_text()
    {
        CacheFixture("plain", "plain.example", "llms.txt");
        CacheFixture("plain", "plain.example", "llms-full.txt");

        var page = Llms(_plain).ReadCachedPage("/guide/configuration.md");

        Assert.Equal("# Configuration\n\nSet SNOTRA_HOME.", page);
    }

    [Theory]
    [InlineData("/unknown/page.md")]
    [InlineData("/../secrets.md")]
    [InlineData("")]
    [InlineData("/")]
    public void ReadPage_returns_null_for_unknown_or_unsafe_paths(string pagePath)
    {
        CacheFixture("rich", "rich.example", "llms.txt");
        CacheFixture("rich", "rich.example", "llms-full.txt");

        Assert.Null(Llms(_rich).ReadCachedPage(pagePath));
    }

    [Fact]
    public void ReadPage_accepts_a_path_without_leading_slash()
    {
        CacheFixture("rich", "rich.example", "llms-full.txt");

        var page = Llms(_rich).ReadCachedPage("csharp/coding-standards.md");

        Assert.Equal("# Coding Standards\n\nUse Allman braces.", page);
    }

    [Fact]
    public void GetLastFetched_returns_the_fetch_time_of_the_index()
    {
        var fetched = new DateTimeOffset(2026, 12, 2, 8, 30, 0, TimeSpan.Zero);
        var metadata = new SourceMetadata(new Dictionary<string, FileMetadata> { ["llms.txt"] = new("\"a\"", fetched) });
        Cache("rich.example", "meta.json", JsonSerializer.Serialize(metadata, SnotraJsonContext.Default.SourceMetadata));

        Assert.Equal(fetched, Llms(_rich).GetLastFetched());
    }

    [Fact]
    public void GetLastFetched_returns_null_without_metadata()
    {
        Assert.Null(Llms(_rich).GetLastFetched());
    }

    [Fact]
    public void GetLastFetched_returns_null_for_corrupt_metadata()
    {
        Cache("rich.example", "meta.json", "{ not json");

        Assert.Null(Llms(_rich).GetLastFetched());
    }
}
