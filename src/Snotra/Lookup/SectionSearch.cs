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
    private const int ExcerptLength = 300;
    private const int ExcerptLeadIn = 60;
    private const int PieceLength = 160;
    private const double ValueLineBonus = 1.5;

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

    /// <summary>A short piece of the section body: the lines that carry the query terms, lines that state a value first.</summary>
    public static string Excerpt(DocSection section, IReadOnlyList<string> terms, SearchStatistics statistics)
    {
        var pieces = new List<(int Order, string Text, double Worth)>();
        var inFence = false;
        var first = string.Empty;
        foreach (var raw in section.Body.Split('\n'))
        {
            var line = string.Join(' ', raw.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                inFence = !inFence;
                continue;
            }

            if (line.Length == 0)
            {
                continue;
            }

            if (first.Length == 0)
            {
                first = line;
            }

            var (worth, anchor) = Worth(line, terms, statistics);
            if (worth <= 0)
            {
                continue;
            }

            if (inFence || line.Contains('=', StringComparison.Ordinal) || line.StartsWith('|'))
            {
                worth *= ValueLineBonus;
            }

            // A line that a section repeats, such as a setting shown in two samples, is shown once.
            var piece = Piece(line, anchor);
            if (pieces.TrueForAll(p => !string.Equals(p.Text, piece, StringComparison.Ordinal)))
            {
                pieces.Add((pieces.Count, piece, worth));
            }
        }

        if (pieces.Count == 0)
        {
            return first.Length == 0 ? section.Heading : Piece(first, 0);
        }

        var chosen = new List<(int Order, string Text, double Worth)>();
        var used = 0;
        foreach (var piece in pieces.OrderByDescending(p => p.Worth).ThenBy(p => p.Order))
        {
            if (chosen.Count > 0 && used + piece.Text.Length > ExcerptLength)
            {
                continue;
            }

            chosen.Add(piece);
            used += piece.Text.Length;
        }

        return string.Join(" ... ", chosen.OrderBy(p => p.Order).Select(p => p.Text));
    }

    /// <summary>What the query terms in a line are worth, each term once, and where the rarest of them stands.</summary>
    private static (double Worth, int Anchor) Worth(string line, IReadOnlyList<string> terms, SearchStatistics statistics)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var worth = 0.0;
        var anchor = 0;
        var rarest = 0.0;
        foreach (var word in Tokenizer.Words(line))
        {
            foreach (var form in Tokenizer.Forms(word.Text).Where(terms.Contains))
            {
                if (seen.Add(form))
                {
                    worth += statistics.Rarity[form];
                }

                if (statistics.Rarity[form] > rarest)
                {
                    rarest = statistics.Rarity[form];
                    anchor = word.Start;
                }
            }
        }

        return (worth, anchor);
    }

    private static string Piece(string line, int anchor)
    {
        if (line.Length <= PieceLength)
        {
            return line;
        }

        var start = Math.Max(0, Math.Min(anchor - ExcerptLeadIn, line.Length - PieceLength));
        return (start > 0 ? "..." : string.Empty) + line.Substring(start, PieceLength) + (start + PieceLength < line.Length ? "..." : string.Empty);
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
