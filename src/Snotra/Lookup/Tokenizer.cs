namespace Snotra.Lookup;

/// <summary>Splits text into words and turns a word into the forms it is indexed and searched by.</summary>
internal static class Tokenizer
{
    private const int MinFoldLength = 4;
    private const int MinStemLength = 3;

    /// <summary>Runs of letters and digits, in their original case, with the position they start at.</summary>
    public static IReadOnlyList<Word> Words(string text)
    {
        var words = new List<Word>();
        var start = -1;
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsLetterOrDigit(text[i]))
            {
                if (start < 0)
                {
                    start = i;
                }

                continue;
            }

            if (start >= 0)
            {
                words.Add(new Word(text[start..i], start));
                start = -1;
            }
        }

        if (start >= 0)
        {
            words.Add(new Word(text[start..], start));
        }

        return words;
    }

    /// <summary>The whole word and, for a camel-case identifier, its parts; all lowercase with plurals folded.</summary>
    public static IReadOnlyList<string> Forms(string word)
    {
        var forms = new List<string> { Fold(word.ToLowerInvariant()) };
        var partStart = 0;
        for (var i = 1; i <= word.Length; i++)
        {
            if (i < word.Length && !IsPartStart(word, i))
            {
                continue;
            }

            if (i - partStart > 1 && i - partStart < word.Length)
            {
                var part = Fold(word[partStart..i].ToLowerInvariant());
                if (!forms.Contains(part))
                {
                    forms.Add(part);
                }
            }

            partStart = i;
        }

        return forms;
    }

    /// <summary>Folds a lowercase plural to its singular: <c>actors</c> to <c>actor</c>, <c>policies</c> to <c>policy</c>.</summary>
    public static string Fold(string lower) => Stem(Singular(lower));

    private static string Singular(string lower)
    {
        if (lower.Length < MinFoldLength || !lower.EndsWith('s') || lower.EndsWith("ss", StringComparison.Ordinal))
        {
            return lower;
        }

        return lower.Length > MinFoldLength && lower.EndsWith("ies", StringComparison.Ordinal)
            ? string.Concat(lower.AsSpan(0, lower.Length - 3), "y")
            : lower[..^1];
    }

    private static string Stem(string word)
    {
        var stem = word;
        if (HasSuffix(word, "ing"))
        {
            stem = Undouble(word[..^3]);
        }
        else if (HasSuffix(word, "ed"))
        {
            stem = Undouble(word[..^2]);
        }
        else if (HasSuffix(word, "ion"))
        {
            stem = word[..^3];
        }

        return stem.Length > MinStemLength && stem.EndsWith('e') ? stem[..^1] : stem;
    }

    private static bool HasSuffix(string word, string suffix) =>
        word.Length - suffix.Length >= MinStemLength && word.EndsWith(suffix, StringComparison.Ordinal);

    private static string Undouble(string stem) =>
        stem.Length > MinStemLength && stem[^1] == stem[^2] && stem[^1] is not ('l' or 's' or 'z')
            ? stem[..^1]
            : stem;

    private static bool IsPartStart(string word, int index)
    {
        if (!char.IsUpper(word[index]))
        {
            return false;
        }

        var previous = word[index - 1];
        if (!char.IsUpper(previous))
        {
            return true;
        }

        return index + 1 < word.Length && char.IsLower(word[index + 1]);
    }
}
