namespace Snotra.Sources.Kinds.Html;

/// <summary>Which pages of a site are mirrored, and how many were not taken and why.</summary>
/// <param name="Pages">Site paths to mirror, at most <paramref name="Limit"/>.</param>
/// <param name="LeftOut">Allowed pages beyond the limit.</param>
/// <param name="Disallowed">Pages robots.txt does not allow.</param>
/// <param name="Limit">The page limit that applied.</param>
internal sealed record HtmlPagePlan(IReadOnlyList<string> Pages, int LeftOut, int Disallowed, int Limit);
