using Snotra.Lookup;
using Snotra.Models;

namespace Snotra.Tests.Lookup;

public sealed class PageGroupingTests
{
    private static SectionHit Hit(string source, string path, string heading, double score) =>
        new(source, path, heading, "x", score);

    [Fact]
    public void Pages_follow_their_best_hit_and_sections_keep_rank_order()
    {
        var best = Hit("s", "/b.md", "B1", 9);
        var second = Hit("s", "/a.md", "A1", 8);
        var third = Hit("s", "/b.md", "B2", 7);

        var pages = PageGrouping.Group([best, second, third]);

        Assert.Equal(
            [new PageHits("s", "/b.md", [best, third]), new PageHits("s", "/a.md", [second])],
            pages,
            PageHitsComparer.Instance);
    }

    [Fact]
    public void The_same_path_in_two_sources_is_two_pages()
    {
        var pages = PageGrouping.Group([Hit("one", "/a.md", "A", 2), Hit("two", "/a.md", "A", 1)]);

        Assert.Equal(["one", "two"], pages.Select(p => p.Source));
    }

    [Fact]
    public void No_hits_give_no_pages()
    {
        Assert.Empty(PageGrouping.Group([]));
    }

    private sealed class PageHitsComparer : IEqualityComparer<PageHits>
    {
        public static PageHitsComparer Instance { get; } = new();

        public bool Equals(PageHits? x, PageHits? y) =>
            x is not null && y is not null && x.Source == y.Source && x.Path == y.Path && x.Sections.SequenceEqual(y.Sections);

        public int GetHashCode(PageHits obj) => HashCode.Combine(obj.Source, obj.Path);
    }
}
