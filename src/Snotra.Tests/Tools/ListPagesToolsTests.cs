using Snotra.Models;
using Snotra.Tests.Support;
using Snotra.Tools;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Tools;

public sealed class ListPagesToolsTests
{
    private static ListPagesTools CreateTools() => new(
        new CachedLibrary().WithFixture("rich", CachedLibrary.Rich).WithFixture("plain", CachedLibrary.Plain).Build());

    [Fact]
    public Task All_sources_are_grouped_by_source_name() => Verify(CreateTools().ListPages());

    [Fact]
    public Task One_source_returns_only_that_source() => Verify(CreateTools().ListPages("rich"));

    [Fact]
    public void One_source_does_not_include_the_other()
    {
        Assert.DoesNotContain("Getting Started", CreateTools().ListPages("rich"));
    }

    [Fact]
    public void Unknown_source_names_the_loaded_sources_and_lists_no_pages()
    {
        var result = CreateTools().ListPages("nope");

        Assert.Equal("Unknown source 'nope'. Loaded sources: rich, plain.", result);
    }

    [Fact]
    public void Source_name_is_matched_ignoring_case()
    {
        Assert.StartsWith("# plain (2 pages)", CreateTools().ListPages("PLAIN"));
    }

    [Fact]
    public void A_source_that_is_not_cached_says_so()
    {
        var tools = new ListPagesTools(new CachedLibrary().WithSource(CachedLibrary.Rich).Build());

        Assert.Equal(
            "# rich\nNot cached yet. Run `snotra refresh` or wait for the server to fetch it.".ReplaceLineEndings("\n"),
            tools.ListPages().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void Without_sources_the_result_explains_how_to_add_one()
    {
        var tools = new ListPagesTools(new CachedLibrary().Build());

        Assert.StartsWith("No sources are loaded.", tools.ListPages());
    }

    [Fact]
    public void The_description_follows_the_header_on_its_own_line()
    {
        var source = new SourceDefinition("plain", new Uri("https://plain.example"), Description: "Plain guides");
        var tools = new ListPagesTools(new CachedLibrary().WithFixture("plain", source).Build());

        Assert.Equal(
            "# plain (2 pages)\nPlain guides\n- Getting Started (/guide/getting-started.md): First steps\n- Configuration (/guide/configuration.md): Settings",
            tools.ListPages().ReplaceLineEndings("\n"));
    }
}
