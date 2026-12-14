using Snotra.Models;

namespace Snotra.Lookup;

internal static class PageGrouping
{
    /// <summary>Groups ranked hits by page. Pages follow their best hit; the sections of a page keep their rank order.</summary>
    public static IReadOnlyList<PageHits> Group(IReadOnlyList<SectionHit> hits) =>
        [.. hits
            .GroupBy(hit => (hit.Source, hit.Path))
            .Select(group => new PageHits(group.Key.Source, group.Key.Path, [.. group]))];
}
