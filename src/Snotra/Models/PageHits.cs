namespace Snotra.Models;

/// <summary>The hit sections of one page, in rank order.</summary>
public sealed record PageHits(string Source, string Path, IReadOnlyList<SectionHit> Sections);
