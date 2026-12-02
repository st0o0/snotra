using Snotra.Tests.Support;
using Snotra.Tools;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Tools;

public sealed class SearchDocsToolsTests
{
    private static SearchDocsTools CreateRichTools() => new(
        new CachedLibrary().WithFixture("rich", CachedLibrary.Rich).Build());

    [Fact]
    public Task Search_over_the_rich_fixture() => Verify(CreateRichTools().SearchDocs("terp hosting"));

    [Fact]
    public void A_heading_match_outranks_a_body_match()
    {
        var library = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/a.md", "# A\n\n## Overview\n\nBuffers buffers buffers are mentioned in the body.", "A")
            .AddPage(CachedLibrary.Rich, "/b.md", "# B\n\n## Buffers\n\nShort.", "B")
            .Build();

        var result = new SearchDocsTools(library).SearchDocs("buffers");

        Assert.True(result.IndexOf("/b.md - Buffers", StringComparison.Ordinal) < result.IndexOf("/a.md - Overview", StringComparison.Ordinal));
        Assert.Contains("/b.md - Buffers", result);
    }

    [Fact]
    public void The_limit_caps_the_number_of_results()
    {
        var library = new CachedLibrary();
        for (var i = 0; i < 10; i++)
        {
            library.AddPage(CachedLibrary.Rich, $"/p{i}.md", $"# Page {i}\n\nThe needle is here.", $"P{i}");
        }

        var result = new SearchDocsTools(library.Build()).SearchDocs("needle", limit: 3);

        Assert.StartsWith("Found 3 section(s)", result);
        Assert.Equal(3, result.Split("[rich]").Length - 1);
    }

    [Fact]
    public void The_default_limit_is_five()
    {
        var library = new CachedLibrary();
        for (var i = 0; i < 10; i++)
        {
            library.AddPage(CachedLibrary.Rich, $"/p{i}.md", $"# Page {i}\n\nThe needle is here.", $"P{i}");
        }

        var result = new SearchDocsTools(library.Build()).SearchDocs("needle");

        Assert.StartsWith("Found 5 section(s)", result);
    }

    [Fact]
    public void No_match_says_so_and_suggests_list_pages()
    {
        var result = CreateRichTools().SearchDocs("zzzzqq");

        Assert.Equal("No section matches 'zzzzqq'. Use list_pages to browse the available pages.", result);
    }

    [Fact]
    public void A_query_without_words_is_rejected()
    {
        Assert.Equal("The query has no searchable words. Give one or more keywords.", CreateRichTools().SearchDocs(" -- "));
    }

    [Fact]
    public void The_source_parameter_limits_the_search()
    {
        var library = new CachedLibrary()
            .WithFixture("rich", CachedLibrary.Rich)
            .WithFixture("plain", CachedLibrary.Plain)
            .Build();
        var tools = new SearchDocsTools(library);

        var result = tools.SearchDocs("install", "rich");

        Assert.StartsWith("No section matches", result);
        Assert.StartsWith("Found 1 section(s)", tools.SearchDocs("install", "plain"));
    }

    [Fact]
    public void An_unknown_source_names_the_loaded_sources()
    {
        Assert.Equal("Unknown source 'x'. Loaded sources: rich.", CreateRichTools().SearchDocs("terp", "x"));
    }
}
