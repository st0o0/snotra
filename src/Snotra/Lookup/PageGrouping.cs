using Snotra.Models;

namespace Snotra.Lookup;

internal static class PageGrouping
{
    /// <summary>Groups ranked hits by page. Pages follow the summed score of their hits, so a page with several hits precedes a page with one slightly better hit; equal sums keep the order of the best hit. The sections of a page keep their rank order.</summary>
    public static IReadOnlyList<PageHits> Group(IReadOnlyList<SectionHit> hits) =>
        [.. hits
            .GroupBy(hit => (hit.Source, hit.Path))
            .OrderByDescending(group => group.Sum(hit => hit.Score))
            .Select(group => new PageHits(group.Key.Source, group.Key.Path, [.. group]))];
}
