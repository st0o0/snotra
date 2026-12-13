using System.Collections.Frozen;

namespace Snotra.Lookup;

/// <summary>English function words that say nothing about the topic of a query. Data, not logic.</summary>
internal static class StopWords
{
    private static readonly FrozenSet<string> Words = FrozenSet.ToFrozenSet(
        [
            "a", "an", "the", "to", "of", "in", "on", "for", "with", "and", "or", "is", "are", "do", "does", "how", "what",
            "when", "which", "should", "can", "i", "my", "it", "this", "that", "be", "use",
        ],
        StringComparer.OrdinalIgnoreCase);

    public static bool Contains(string word) => Words.Contains(word);
}
