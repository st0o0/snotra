using Snotra.Models;
using Snotra.Tests.Support;
using Snotra.Tools;

namespace Snotra.Tests.Tools;

public sealed class SourceCapabilitiesTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static FakeDocSource Searchable() =>
        new FakeDocSource(FakeLibrary.Definition("docs"), SourceKind.Negotiated, searchable: true, hasIndex: true, [new PageEntry("Guide", "/guide.md", null, null)])
            .WithPage("/guide.md", "# Guide\n\n## Buffers\n\nUse bounded buffers.");

    private static FakeDocSource OnDemand(bool hasIndex = false) =>
        new(FakeLibrary.Definition("live"), SourceKind.Negotiated, searchable: false, hasIndex);

    [Fact]
    public void Search_over_mixed_sources_returns_hits_and_names_the_source_that_was_not_searched()
    {
        var tools = new SearchDocsTools(FakeLibrary.Build(Searchable(), OnDemand()));

        var result = tools.SearchDocs("buffers");

        Assert.Contains("[docs] /guide.md\n- Buffers: ", result.ReplaceLineEndings("\n"), StringComparison.Ordinal);
        Assert.Contains("Not searched: live (kind negotiated has no searchable index; read its pages with read_page).", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Search_of_only_an_on_demand_source_finds_nothing_and_says_why()
    {
        var tools = new SearchDocsTools(FakeLibrary.Build(Searchable(), OnDemand()));

        var result = tools.SearchDocs("buffers", "live");

        Assert.StartsWith("No section matches 'buffers'.", result, StringComparison.Ordinal);
        Assert.Contains("Not searched: live", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Search_without_an_on_demand_source_adds_no_notice()
    {
        var tools = new SearchDocsTools(FakeLibrary.Build(Searchable()));

        Assert.DoesNotContain("Not searched", tools.SearchDocs("buffers"), StringComparison.Ordinal);
    }

    [Fact]
    public void Listing_a_source_without_an_index_says_pages_are_read_by_url()
    {
        var tools = new ListPagesTools(FakeLibrary.Build(OnDemand()));

        Assert.Equal(
            "# live\nThis source has no index. Read its pages by URL with read_page.".ReplaceLineEndings("\n"),
            tools.ListPages().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void Listing_a_source_with_an_index_that_is_not_cached_still_says_not_cached()
    {
        var tools = new ListPagesTools(FakeLibrary.Build(OnDemand(hasIndex: true)));

        Assert.Contains("Not cached yet.", tools.ListPages(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reading_a_missing_page_of_a_source_without_an_index_asks_for_a_url()
    {
        var tools = new ReadPageTools(FakeLibrary.Build(OnDemand()));

        var result = await tools.ReadPage("live", "/x", cancellationToken: Ct);

        Assert.Contains("no index", result, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pages_are_read_through_the_source()
    {
        var tools = new ReadPageTools(FakeLibrary.Build(Searchable()));

        var result = await tools.ReadPage("docs", "/guide.md", cancellationToken: Ct);

        Assert.StartsWith("# Guide", result, StringComparison.Ordinal);
    }
}
