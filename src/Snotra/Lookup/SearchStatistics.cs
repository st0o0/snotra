namespace Snotra.Lookup;

/// <summary>What a query term is worth among the searched sections, and how long those sections are on average.</summary>
internal sealed record SearchStatistics(double AverageLength, IReadOnlyDictionary<string, double> Rarity);
