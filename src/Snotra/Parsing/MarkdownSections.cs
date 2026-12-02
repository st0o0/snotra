using System.Text;
using System.Text.RegularExpressions;
using Snotra.Models;

namespace Snotra.Parsing;

internal static partial class MarkdownSections
{
    [GeneratedRegex(@"\s+#+$")]
    private static partial Regex ClosingHashes();

    public static IReadOnlyList<DocSection> Parse(string markdown)
    {
        var sections = new List<DocSection>();
        var lines = new List<string>();
        var level = 0;
        var heading = string.Empty;
        var headingLine = string.Empty;
        var inFence = false;

        foreach (var line in MarkdownLines.Split(markdown))
        {
            var isFenceLine = MarkdownLines.ToggleFence(line, ref inFence);
            var nextLevel = isFenceLine || inFence ? 0 : MarkdownLines.HeadingLevel(line);
            if (nextLevel == 0)
            {
                lines.Add(line);
                continue;
            }

            Flush(sections, level, heading, headingLine, lines);
            level = nextLevel;
            heading = ClosingHashes().Replace(line[nextLevel..].Trim(), string.Empty);
            headingLine = line.Trim();
            lines.Clear();
        }

        Flush(sections, level, heading, headingLine, lines);
        return sections;
    }

    public static string? Extract(string markdown, string heading)
    {
        var wanted = heading.Trim().TrimStart('#').Trim();
        var sections = Parse(markdown);
        var start = -1;
        for (var i = 0; i < sections.Count; i++)
        {
            if (sections[i].Level > 0 && string.Equals(sections[i].Heading, wanted, StringComparison.OrdinalIgnoreCase))
            {
                start = i;
                break;
            }
        }

        if (start < 0)
        {
            return null;
        }

        var text = new StringBuilder(sections[start].Text);
        for (var i = start + 1; i < sections.Count && sections[i].Level > sections[start].Level; i++)
        {
            text.Append("\n\n").Append(sections[i].Text);
        }

        return text.ToString();
    }

    private static void Flush(List<DocSection> sections, int level, string heading, string headingLine, List<string> lines)
    {
        var body = string.Join('\n', lines).Trim();
        if (level == 0 && body.Length == 0)
        {
            return;
        }

        var text = level == 0 ? body : body.Length == 0 ? headingLine : $"{headingLine}\n\n{body}";
        sections.Add(new DocSection(level, heading, body, text));
    }
}
