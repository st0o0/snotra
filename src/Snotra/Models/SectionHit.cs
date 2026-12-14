namespace Snotra.Models;

/// <summary>A ranked section. <paramref name="IsLeadIn"/> marks the text before the first heading, whose <paramref name="Heading"/> is the page title.</summary>
public sealed record SectionHit(string Source, string Path, string Heading, string Excerpt, double Score, bool IsLeadIn = false);
