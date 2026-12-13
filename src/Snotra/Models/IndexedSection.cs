namespace Snotra.Models;

/// <summary>A section with the weighted count of every term in its heading and body, of every term in its page's title and description, and its length in words.</summary>
internal sealed record IndexedSection(PageEntry Page, DocSection Section, IReadOnlyDictionary<string, double> Weights, IReadOnlyDictionary<string, double> PageWeights, int Length);
