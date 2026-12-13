using Snotra.Lookup;
using Snotra.Models;
using Snotra.Tests.Support;
using Snotra.Tools;

namespace Snotra.Tests.Lookup;

public sealed class SectionSearchTests
{
    private static readonly string Filler = string.Concat(Enumerable.Repeat("lorem ipsum dolor sit amet ", 40));

    private static IReadOnlyList<SectionHit> Search(CachedLibrary pages, string query)
    {
        var library = pages.Build();
        return library.Search(library.Sources, SectionSearch.Terms(query), 10);
    }

    private static string[] Found(IReadOnlyList<SectionHit> hits) => [.. hits.Select(h => $"{h.Path} - {h.Heading}")];

    [Fact]
    public void Function_words_are_left_out_of_a_query_that_has_other_words()
    {
        Assert.Equal(["writ", "startup", "gat"], SectionSearch.Terms("How do I write a startup gate?"));
    }

    [Fact]
    public void A_query_of_function_words_only_keeps_its_words()
    {
        Assert.Equal(["how", "to"], SectionSearch.Terms("how to"));
    }

    [Fact]
    public void Query_terms_are_folded_and_not_repeated()
    {
        Assert.Equal(["actor", "ivalidateopt", "validat", "opt"], SectionSearch.Terms("actors Actor IValidateOptions options"));
    }

    [Fact]
    public void A_word_does_not_match_inside_another_word()
    {
        var pages = new CachedLibrary().AddPage(CachedLibrary.Rich, "/a.md", "# A\n\n## Halt\n\nStop the store.", "A");

        var result = new SearchDocsTools(pages.Build()).SearchDocs("to");

        Assert.Equal("No section matches 'to'. Use list_pages to browse the available pages.", result);
    }

    [Fact]
    public void Function_words_do_not_decide_the_ranking()
    {
        var chatter = string.Concat(Enumerable.Repeat("How do I write a thing. ", 30));
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/long.md", $"# Long\n\n## Chatter\n\n{chatter}", "Long")
            .AddPage(CachedLibrary.Rich, "/gates.md", "# Gates\n\n## Define\n\nA startup gate blocks the start.", "Gates");

        var hits = Search(pages, "how do I write a startup gate");

        Assert.Equal("/gates.md - Define", Found(hits)[0]);
    }

    [Fact]
    public void A_rare_word_weighs_more_than_a_common_one()
    {
        var pages = new CachedLibrary();
        for (var i = 0; i < 6; i++)
        {
            pages.AddPage(CachedLibrary.Rich, $"/common{i}.md", "Widget widget widget notes.", $"C{i}");
        }

        pages.AddPage(CachedLibrary.Rich, "/rare.md", "The sprocket is here.", "R");

        var hits = Search(pages, "widget sprocket");

        Assert.Equal(7, hits.Count);
        Assert.Equal("/rare.md", hits[0].Path);
    }

    [Fact]
    public void A_long_section_does_not_win_by_length()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/long.md", $"The needle is here. {Filler}", "Long")
            .AddPage(CachedLibrary.Rich, "/short.md", "The needle is here.", "Short");

        var hits = Search(pages, "needle");

        Assert.Equal(["/short.md", "/long.md"], hits.Select(h => h.Path));
    }

    [Fact]
    public void Singular_and_plural_match()
    {
        var pages = new CachedLibrary().AddPage(CachedLibrary.Rich, "/a.md", "One actor per job.", "A");

        var hit = Assert.Single(Search(pages, "actors"));

        Assert.Equal("/a.md", hit.Path);
    }

    [Fact]
    public void A_verb_in_the_query_matches_its_gerund_in_a_heading()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/design.md", "# Design\n\n## Naming\n\nUse kebab case.", "Design")
            .AddPage(CachedLibrary.Rich, "/other.md", "# Other\n\n## Lifetime\n\nActors live long.", "Other");

        var hits = Search(pages, "how should I name actors");

        Assert.Equal("/design.md - Naming", Found(hits)[0]);
    }

    [Theory]
    [InlineData("Validation runs at startup.", "validate")]
    [InlineData("The actor is stopped.", "stop")]
    public void A_word_matches_its_other_forms(string body, string query)
    {
        var pages = new CachedLibrary().AddPage(CachedLibrary.Rich, "/a.md", body, "A");

        var hit = Assert.Single(Search(pages, query));

        Assert.Equal("/a.md", hit.Path);
    }

    [Fact]
    public void A_heading_match_outranks_repetition_in_a_short_body()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/members.md", "# Members\n\n## Extensions\n\nSprocket and sprocket.", "Members")
            .AddPage(CachedLibrary.Rich, "/guide.md", $"# Guide\n\n## Sprocket rules\n\nInject the sprocket. {string.Concat(Enumerable.Repeat("lorem ipsum dolor sit amet ", 6))}", "Guide");

        var hits = Search(pages, "sprocket");

        Assert.Equal(["/guide.md - Sprocket rules", "/members.md - Extensions"], Found(hits));
    }

    [Fact]
    public void The_parts_of_an_identifier_match()
    {
        var pages = new CachedLibrary().AddPage(CachedLibrary.Rich, "/a.md", "Implement `IValidateOptions` in a class.", "A");

        var hit = Assert.Single(Search(pages, "validate options"));

        Assert.Equal("/a.md", hit.Path);
    }

    [Fact]
    public void The_whole_identifier_outranks_its_separate_parts()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/words.md", "You validate the options in a class.", "Words")
            .AddPage(CachedLibrary.Rich, "/identifier.md", "Implement `IValidateOptions` in a class.", "Identifier");

        var hits = Search(pages, "IValidateOptions");

        Assert.Equal(["/identifier.md", "/words.md"], hits.Select(h => h.Path));
    }

    [Fact]
    public void The_page_title_counts_for_the_sections_of_the_page()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/other.md", "# Other\n\n## Defaults\n\nThe values are fixed.", "Other things")
            .AddPage(CachedLibrary.Rich, "/backoff.md", "# Helpers\n\n## Defaults\n\nThe values are fixed.", "Backoff helpers");

        var hits = Search(pages, "backoff defaults");

        Assert.Equal(["/backoff.md", "/other.md"], hits.Where(h => h.Heading == "Defaults").Select(h => h.Path));
    }

    [Fact]
    public void A_match_in_the_section_outranks_a_match_in_the_page_title_only()
    {
        var pages = new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/titled.md", "# Helpers\n\n## Notes\n\nNothing about it here.", "Backoff")
            .AddPage(CachedLibrary.Rich, "/body.md", "# Guide\n\n## Restart\n\nUse a backoff here.", "Guide");

        var hits = Search(pages, "backoff");

        Assert.Equal("/body.md - Restart", Found(hits)[0]);
    }

    [Fact]
    public void Equal_scores_keep_the_order_of_the_pages()
    {
        var pages = new CachedLibrary();
        for (var i = 0; i < 4; i++)
        {
            pages.AddPage(CachedLibrary.Rich, $"/p{i}.md", "The needle is here.", $"P{i}");
        }

        var hits = Search(pages, "needle");

        Assert.Equal(["/p0.md", "/p1.md", "/p2.md", "/p3.md"], hits.Select(h => h.Path));
    }

    [Fact]
    public void The_excerpt_starts_before_the_rarest_term_as_a_whole_word()
    {
        var body = "needlework " + string.Concat(Enumerable.Repeat("filler ", 19)) + "needle tail";
        var section = new DocSection(2, "Sewing", body, $"## Sewing\n\n{body}");
        var statistics = new SearchStatistics(10, new Dictionary<string, double> { ["filler"] = 0.1, ["needl"] = 2.0 });

        var excerpt = SectionSearch.Excerpt(section, SectionSearch.Terms("filler needle"), statistics);

        Assert.Equal("...ler filler filler filler filler filler filler filler filler needle tail", excerpt);
    }

    [Fact]
    public void The_excerpt_of_a_section_without_body_is_its_heading()
    {
        var section = new DocSection(2, "Sewing", string.Empty, "## Sewing");
        var statistics = new SearchStatistics(10, new Dictionary<string, double> { ["sewing"] = 1.0 });

        Assert.Equal("Sewing", SectionSearch.Excerpt(section, ["sewing"], statistics));
    }
}
