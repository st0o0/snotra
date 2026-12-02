namespace Snotra.Tools;

internal static class OutputLimit
{
    internal const int MaxLength = 50_000;
    private const string TruncationNotice = "\n\n[Output truncated. Read one section with the heading parameter, or narrow the query.]";

    public static string Truncate(string output)
    {
        if (output.Length <= MaxLength)
        {
            return output;
        }

        var cutoff = output.LastIndexOf('\n', MaxLength);
        if (cutoff < MaxLength / 2)
        {
            cutoff = MaxLength;
        }

        return string.Concat(output.AsSpan(0, cutoff), TruncationNotice);
    }
}
