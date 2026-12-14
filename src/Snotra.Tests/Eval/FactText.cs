namespace Snotra.Tests.Eval;

internal static class FactText
{
    /// <summary>Collapses every run of whitespace to one space and trims, so a literal spread over lines still matches.</summary>
    public static string Normalize(string text) =>
        string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public static bool Contains(string text, string literal) =>
        Normalize(text).Contains(Normalize(literal), StringComparison.Ordinal);

    /// <summary>The length with line endings counted as one character, so the count is the same on every platform.</summary>
    public static int Length(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Length;
}
