using Snotra.Models;

namespace Snotra.Lookup;

/// <summary>Ranks sections against a query with BM25 over whole words, weighted by where a word stands.</summary>
internal static class SectionSearch
{
    private const int BodyWeight = 1;
    private const int HeadingWeight = 3;
    private const int TitleWeight = 2;
    private const int DescriptionWeight = 1;
    private const double Saturation = 1.2;
    private const double LengthNormalisation = 0.75;
    private const double PageShare = 0.5;
    private const double PartShare = 0.5;
    private const double HeadingShare = 0.25;
    private const int ExcerptLength = 200;
    private const int ExcerptLeadIn = 60;

    /// <summary>The terms a query is searched by. Function words are left out unless the query has nothing else.</summary>
    public static IReadOnlyList<string> Terms(string query)
    {
        var all = new List<string>();
        var content = new List<string>();

        foreach (var word in Tokenizer.Words(query))
        {
            var isStopWord = StopWords.Contains(word.Text);
            foreach (var form in Tokenizer.Forms(word.Text))
            {
                AddOnce(all, form);
                if (!isStopWord)
                {
                    AddOnce(content, form);
                }
            }
        }

        return content.Count > 0 ? content : all;
    }

    public static IndexedSection Index(PageEntry page, DocSection section)
    {
        var pageWeights = new Dictionary<string, double>(StringComparer.Ordinal);
        Add(pageWeights, page.Title, TitleWeight);
        Add(pageWeights, page.Description, DescriptionWeight);

        var weights = new Dictionary<string, double>(StringComparer.Ordinal);
        var length = Add(weights, section.Heading, HeadingWeight) + Add(weights, section.Body, BodyWeight);
        var headingTerms = new Dictionary<string, double>(StringComparer.Ordinal);
        Add(headingTerms, section.Heading, HeadingWeight);
        return new IndexedSection(page, section, weights, pageWeights, length, headingTerms.Keys.ToHashSet(StringComparer.Ordinal));
    }

    public static SearchStatistics Statistics(IReadOnlyList<IndexedSection> sections, IReadOnlyList<string> terms)
    {
        var rarity = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var term in terms)
        {
            var containing = sections.Count(s => s.Weights.ContainsKey(term) || s.PageWeights.ContainsKey(term));
            rarity[term] = Math.Log(1 + ((sections.Count - containing + 0.5) / (containing + 0.5)));
        }

        var averageLength = sections.Count == 0 ? 0 : sections.Average(s => s.Length);
        return new SearchStatistics(averageLength, rarity);
    }

    public static double Score(IndexedSection section, IReadOnlyList<string> terms, SearchStatistics statistics)
    {
        var relativeLength = statistics.AverageLength > 0 ? section.Length / statistics.AverageLength : 1;
        var damping = Saturation * (1 - LengthNormalisation + (LengthNormalisation * relativeLength));

        var score = 0.0;
        foreach (var term in terms)
        {
            if (section.Weights.TryGetValue(term, out var weight))
            {
                score += statistics.Rarity[term] * weight / (weight + damping);
            }

            // A word in the heading says what the section is about, however long the section is.
            if (section.HeadingTerms.Contains(term))
            {
                score += HeadingShare * statistics.Rarity[term];
            }

            // What the page is about counts for each of its sections, but less than the section's own words
            // and without the bonus a short section gets.
            if (section.PageWeights.TryGetValue(term, out var pageWeight))
            {
                score += PageShare * statistics.Rarity[term] * pageWeight / (pageWeight + Saturation);
            }
        }

        return score;
    }

    /// <summary>A short piece of the section body around the rarest query term it contains.</summary>
    public static string Excerpt(DocSection section, IReadOnlyList<string> terms, SearchStatistics statistics)
    {
        var text = string.Join(' ', section.Body.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (text.Length == 0)
        {
            return section.Heading;
        }

        var start = Math.Max(0, Anchor(text, terms, statistics) - ExcerptLeadIn);
        var length = Math.Min(ExcerptLength, text.Length - start);
        var excerpt = text.Substring(start, length);
        return (start > 0 ? "..." : string.Empty) + excerpt + (start + length < text.Length ? "..." : string.Empty);
    }

    private static int Anchor(string text, IReadOnlyList<string> terms, SearchStatistics statistics)
    {
        var words = Tokenizer.Words(text);
        foreach (var term in terms.OrderByDescending(t => statistics.Rarity[t]))
        {
            foreach (var word in words)
            {
                if (Tokenizer.Forms(word.Text).Contains(term))
                {
                    return word.Start;
                }
            }
        }

        return 0;
    }

    private static int Add(Dictionary<string, double> weights, string? text, int weight)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        var words = Tokenizer.Words(text);
        foreach (var word in words)
        {
            // The first form is the whole word; the others are parts of an identifier and count half.
            var forms = Tokenizer.Forms(word.Text);
            for (var i = 0; i < forms.Count; i++)
            {
                weights[forms[i]] = weights.GetValueOrDefault(forms[i]) + (i == 0 ? weight : weight * PartShare);
            }
        }

        return words.Count;
    }

    private static void AddOnce(List<string> terms, string term)
    {
        if (!terms.Contains(term))
        {
            terms.Add(term);
        }
    }
}
