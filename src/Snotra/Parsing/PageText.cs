using System.Text;

namespace Snotra.Parsing;

internal static class PageText
{
    private const string FrontMatterMarker = "---";
    private const string ContainerMarker = ":::";
    private const string FenceMarker = "```";

    public static string Clean(string page)
    {
        var lines = page.ReplaceLineEndings("\n").Split('\n');
        var builder = new StringBuilder(page.Length);
        var inFence = false;
        var previousBlank = true;

        for (var i = SkipFrontMatter(lines); i < lines.Length; i++)
        {
            var line = lines[i];
            var trimmed = line.TrimStart();

            if (trimmed.StartsWith(FenceMarker, StringComparison.Ordinal))
            {
                inFence = !inFence;
            }
            else if (!inFence && trimmed.StartsWith(ContainerMarker, StringComparison.Ordinal))
            {
                var title = ContainerTitle(trimmed);
                if (title is null)
                {
                    continue;
                }

                line = $"**{title}**";
            }

            var blank = !inFence && string.IsNullOrWhiteSpace(line);
            if (blank && previousBlank)
            {
                continue;
            }

            builder.Append(line).Append('\n');
            previousBlank = blank;
        }

        return builder.ToString().TrimEnd();
    }

    private static int SkipFrontMatter(string[] lines)
    {
        var first = 0;
        while (first < lines.Length && string.IsNullOrWhiteSpace(lines[first]))
        {
            first++;
        }

        if (first >= lines.Length || lines[first].TrimEnd() != FrontMatterMarker)
        {
            return 0;
        }

        for (var i = first + 1; i < lines.Length; i++)
        {
            if (lines[i].TrimEnd() == FrontMatterMarker)
            {
                return i + 1;
            }
        }

        return 0;
    }

    private static string? ContainerTitle(string marker)
    {
        var rest = marker.AsSpan(ContainerMarker.Length).Trim();
        var space = rest.IndexOf(' ');
        if (space < 0)
        {
            return null;
        }

        var title = rest[(space + 1)..].Trim();
        return title.IsEmpty ? null : title.ToString();
    }
}
