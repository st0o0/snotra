using System.Text;
using Snotra.Models;

namespace Snotra.Lookup;

internal static class SectionSearch
{
    private const int HeadingBoost = 10;
    private const int ExcerptLength = 200;
    private const int ExcerptLeadIn = 60;

    public static IReadOnlyList<string> Terms(string query)
    {
        var terms = new List<string>();
        var word = new StringBuilder();

        foreach (var c in query)
        {
            if (char.IsLetterOrDigit(c))
            {
                word.Append(char.ToLowerInvariant(c));
                continue;
            }

            AddTerm(terms, word);
        }

        AddTerm(terms, word);
        return terms;
    }

    public static int Score(DocSection section, IReadOnlyList<string> terms)
    {
        var score = 0;
        foreach (var term in terms)
        {
            score += Count(section.Body, term);
            score += Count(section.Heading, term) * HeadingBoost;
        }

        return score;
    }

    public static string Excerpt(DocSection section, IReadOnlyList<string> terms)
    {
        var text = string.Join(' ', section.Body.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (text.Length == 0)
        {
            return section.Heading;
        }

        var first = -1;
        foreach (var term in terms)
        {
            var at = text.IndexOf(term, StringComparison.OrdinalIgnoreCase);
            if (at >= 0 && (first < 0 || at < first))
            {
                first = at;
            }
        }

        var start = Math.Max(0, first - ExcerptLeadIn);
        var length = Math.Min(ExcerptLength, text.Length - start);
        var excerpt = text.Substring(start, length);
        return (start > 0 ? "..." : string.Empty) + excerpt + (start + length < text.Length ? "..." : string.Empty);
    }

    private static void AddTerm(List<string> terms, StringBuilder word)
    {
        if (word.Length == 0)
        {
            return;
        }

        var term = word.ToString();
        word.Clear();
        if (!terms.Contains(term))
        {
            terms.Add(term);
        }
    }

    private static int Count(string text, string term)
    {
        var count = 0;
        var at = 0;
        while ((at = text.IndexOf(term, at, StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            count++;
            at += term.Length;
        }

        return count;
    }
}
