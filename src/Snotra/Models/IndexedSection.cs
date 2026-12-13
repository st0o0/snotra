namespace Snotra.Models;

/// <summary>A section with the weighted count of every term in its heading and body, of every term in its page's title and description, its length in words and the terms of its heading.</summary>
internal sealed record IndexedSection(
    PageEntry Page,
    DocSection Section,
    IReadOnlyDictionary<string, double> Weights,
    IReadOnlyDictionary<string, double> PageWeights,
    int Length,
    IReadOnlySet<string> HeadingTerms);
