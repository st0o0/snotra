namespace Snotra.Tests.Eval;

/// <summary>An acceptable answer: a page of a source, optionally narrowed to one section. Without a heading any section of the page counts.</summary>
internal sealed record GoldenTarget(string Source, string Path, string? Heading = null);
