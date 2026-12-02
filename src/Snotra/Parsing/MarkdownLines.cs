namespace Snotra.Parsing;

internal static class MarkdownLines
{
    public static string[] Split(string text) => text.ReplaceLineEndings("\n").Split('\n');

    public static bool ToggleFence(string line, ref bool inFence)
    {
        var trimmed = line.TrimStart();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal) && !trimmed.StartsWith("~~~", StringComparison.Ordinal))
        {
            return false;
        }

        inFence = !inFence;
        return true;
    }

    public static int HeadingLevel(string line)
    {
        var level = 0;
        while (level < line.Length && line[level] == '#')
        {
            level++;
        }

        return level is > 0 and <= 6 && level < line.Length && line[level] == ' ' ? level : 0;
    }
}
