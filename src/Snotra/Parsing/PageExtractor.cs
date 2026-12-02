namespace Snotra.Parsing;

internal static class PageExtractor
{
    public static string? FromFrontMatter(string fullText, string pagePath)
    {
        var lines = MarkdownLines.Split(fullText);
        var starts = FindFrontMatterBlocks(lines);

        for (var i = 0; i < starts.Count; i++)
        {
            if (!string.Equals(starts[i].Url, pagePath, StringComparison.Ordinal))
            {
                continue;
            }

            var from = starts[i].Index + 3;
            var to = i + 1 < starts.Count ? starts[i + 1].Index : lines.Length;
            return Join(lines, from, to);
        }

        return null;
    }

    public static string? FromHeading(string fullText, string title)
    {
        var lines = MarkdownLines.Split(fullText);
        var inFence = false;
        var start = -1;
        var startLevel = 0;

        for (var i = 0; i < lines.Length; i++)
        {
            if (MarkdownLines.ToggleFence(lines[i], ref inFence) || inFence)
            {
                continue;
            }

            var level = MarkdownLines.HeadingLevel(lines[i]);
            if (level == 0)
            {
                continue;
            }

            if (start < 0)
            {
                if (string.Equals(lines[i][level..].Trim(), title, StringComparison.Ordinal))
                {
                    start = i;
                    startLevel = level;
                }
            }
            else if (level <= startLevel)
            {
                return Join(lines, start, i);
            }
        }

        return start < 0 ? null : Join(lines, start, lines.Length);
    }

    private static List<(int Index, string Url)> FindFrontMatterBlocks(string[] lines)
    {
        var blocks = new List<(int, string)>();
        var inFence = false;
        for (var i = 0; i + 2 < lines.Length; i++)
        {
            if (MarkdownLines.ToggleFence(lines[i], ref inFence) || inFence)
            {
                continue;
            }

            if (lines[i] == "---" && lines[i + 2] == "---" && lines[i + 1].StartsWith("url:", StringComparison.Ordinal))
            {
                blocks.Add((i, lines[i + 1]["url:".Length..].Trim()));
            }
        }

        return blocks;
    }

    private static string Join(string[] lines, int from, int to) =>
        string.Join('\n', lines[from..to]).Trim();
}
