using Snotra.Models;

namespace Snotra.Tests.Eval;

internal static class RankResolver
{
    /// <summary>The 1-based position of the first hit that matches an acceptable target, or null when none does.</summary>
    public static int? Rank(IReadOnlyList<SectionHit> hits, IReadOnlyList<GoldenTarget> targets)
    {
        for (var i = 0; i < hits.Count; i++)
        {
            if (targets.Any(t => Matches(hits[i], t)))
            {
                return i + 1;
            }
        }

        return null;
    }

    public static bool Matches(SectionHit hit, GoldenTarget target) =>
        string.Equals(hit.Source, target.Source, StringComparison.OrdinalIgnoreCase)
        && string.Equals(hit.Path, target.Path, StringComparison.Ordinal)
        && (target.Heading is null || string.Equals(hit.Heading, target.Heading, StringComparison.OrdinalIgnoreCase));
}
