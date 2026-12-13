namespace Snotra.Models;

/// <summary>The sections found for a list of requested headings, and the requested headings that matched nothing.</summary>
internal sealed record SectionSelection(string? Text, IReadOnlyList<string> NotFound);
