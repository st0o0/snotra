using Snotra.Lookup;
using Snotra.Models;
using Snotra.Tests.Support;

namespace Snotra.Tests.Eval;

public sealed class RankResolverTests
{
    private static SectionHit Hit(string source, string path, string heading) => new(source, path, heading, "excerpt", 1);

    [Fact]
    public void A_target_without_heading_matches_any_section_of_the_page()
    {
        var hits = new[] { Hit("a", "/x.md", "Other"), Hit("a", "/p.md", "Some section") };

        Assert.Equal(2, RankResolver.Rank(hits, [new GoldenTarget("a", "/p.md")]));
    }

    [Fact]
    public void A_target_with_heading_matches_only_that_section()
    {
        var hits = new[] { Hit("a", "/p.md", "Intro"), Hit("a", "/p.md", "Setup"), Hit("a", "/p.md", "Usage") };

        Assert.Equal(2, RankResolver.Rank(hits, [new GoldenTarget("a", "/p.md", "Setup")]));
    }

    [Fact]
    public void The_same_page_of_another_source_does_not_match()
    {
        var hits = new[] { Hit("b", "/p.md", "Setup") };

        Assert.Null(RankResolver.Rank(hits, [new GoldenTarget("a", "/p.md", "Setup")]));
    }

    [Fact]
    public void The_first_hit_of_any_acceptable_target_decides_the_rank()
    {
        var hits = new[] { Hit("a", "/x.md", "X"), Hit("a", "/q.md", "Q"), Hit("a", "/p.md", "P") };

        Assert.Equal(2, RankResolver.Rank(hits, [new GoldenTarget("a", "/p.md"), new GoldenTarget("a", "/q.md")]));
    }

    [Fact]
    public void No_match_gives_no_rank()
    {
        var hits = new[] { Hit("a", "/x.md", "X") };

        Assert.Null(RankResolver.Rank(hits, [new GoldenTarget("a", "/p.md")]));
    }

    [Fact]
    public void Only_the_first_ten_results_are_considered()
    {
        var library = Library(11);
        var evaluator = new RetrievalEvaluator(library);
        var target = new GoldenTarget("docs", "/p11.md");

        var result = evaluator.Evaluate(new GoldenQuery("needle", QueryCategory.Keyword, [target]));

        Assert.Null(result.Rank);
        Assert.Equal("/p1.md", result.Top?.Path);
    }

    [Fact]
    public void The_evaluator_ranks_with_the_search_path_of_the_tool()
    {
        var library = Library(3);
        var evaluator = new RetrievalEvaluator(library);

        var result = evaluator.Evaluate(new GoldenQuery("needle", QueryCategory.Keyword, [new GoldenTarget("docs", "/p3.md")]));

        Assert.Equal(3, result.Rank);
    }

    private static DocumentationLibrary Library(int pages)
    {
        var entries = Enumerable.Range(1, pages).Select(i => new PageEntry($"P{i}", $"/p{i}.md", null, null)).ToList();
        var source = new FakeDocSource(FakeLibrary.Definition("docs"), SourceKind.Negotiated, searchable: true, hasIndex: true, entries);
        for (var i = 1; i <= pages; i++)
        {
            // Earlier pages repeat the term more often, so they rank higher.
            source.WithPage($"/p{i}.md", $"# P{i}\n\n{string.Concat(Enumerable.Repeat("needle ", pages - i + 1))}");
        }

        return FakeLibrary.Build(source);
    }
}
