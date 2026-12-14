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

        Assert.True(result.IndexOf("[rich] /b.md", StringComparison.Ordinal) < result.IndexOf("[rich] /a.md", StringComparison.Ordinal));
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

        Assert.StartsWith("Found 3 section(s) on 3 page(s)", result);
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

        Assert.StartsWith("Found 5 section(s) on 5 page(s)", result);
    }

    private static SearchDocsTools CreateGroupedTools() => new(new CachedLibrary()
        .AddPage(CachedLibrary.Rich, "/akka/backoff.md", "# Resilience\n\n## BackoffOnFailure\n\nRestart with backoff after a failure.\n\n## Defaults\n\nThe backoff defaults are sane.\n\n## Unrelated\n\nNothing here.", "Resilience")
        .AddPage(CachedLibrary.Rich, "/akka/supervision.md", "# Supervision\n\n## Backoff for persistent actors\n\nUse a backoff supervisor.", "Supervision")
        .Build());

    [Fact]
    public Task Hits_of_one_page_are_grouped_with_a_read_call() => Verify(CreateGroupedTools().SearchDocs("backoff"));

    [Fact]
    public void A_lead_in_hit_is_left_out_of_the_read_call()
    {
        var library = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/a.md", "Zebra crossing rules apply here.\n\n## Stripes\n\nZebra stripes are painted.", "Crossing")
            .Build();

        var result = new SearchDocsTools(library).SearchDocs("zebra").ReplaceLineEndings("\n");

        Assert.Contains("Read: read_page(source: \"rich\", path: \"/a.md\", heading: \"Stripes\")", result);
        Assert.Contains("- Crossing: ", result);
    }

    [Fact]
    public void A_page_with_only_a_lead_in_hit_has_a_read_call_without_heading()
    {
        var library = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/a.md", "Zebra crossing rules apply here.\n\n## Stripes\n\nPainted.", "Crossing")
            .Build();

        var result = new SearchDocsTools(library).SearchDocs("zebra").ReplaceLineEndings("\n");

        Assert.EndsWith("Read: read_page(source: \"rich\", path: \"/a.md\")", result);
    }

    [Fact]
    public async Task The_headings_of_the_read_call_return_every_hit_section()
    {
        var library = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/akka/backoff.md", "# Backoff\n\n## BackoffOnFailure\n\nRestart with backoff.\n\n## Defaults\n\nThe backoff defaults.\n\n## Unrelated\n\nNothing.", "Backoff")
            .Build();

        var read = await new ReadPageTools(library).ReadPage("rich", "/akka/backoff.md", "BackoffOnFailure; Defaults", TestContext.Current.CancellationToken);

        Assert.Equal("## BackoffOnFailure\n\nRestart with backoff.\n\n## Defaults\n\nThe backoff defaults.", read.ReplaceLineEndings("\n"));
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
        Assert.StartsWith("Found 1 section(s) on 1 page(s)", tools.SearchDocs("install", "plain"));
    }

    [Fact]
    public void An_unknown_source_names_the_loaded_sources()
    {
        Assert.Equal("Unknown source 'x'. Loaded sources: rich.", CreateRichTools().SearchDocs("terp", "x"));
    }
}
