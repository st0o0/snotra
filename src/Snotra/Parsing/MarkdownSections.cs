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

    [GeneratedRegex(@"!?\[([^\]]*)\]\([^)]*\)")]
    private static partial Regex Link();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    /// <summary>Reduces a heading to the text a reader sees: link syntax and inline marks dropped, whitespace collapsed.</summary>
    public static string PlainText(string heading)
    {
        var text = Link().Replace(heading, "$1");
        text = text.Replace("`", string.Empty, StringComparison.Ordinal)
            .Replace("*", string.Empty, StringComparison.Ordinal)
            .Replace("_", string.Empty, StringComparison.Ordinal)
            .Replace("~", string.Empty, StringComparison.Ordinal);
        return Whitespace().Replace(text, " ").Trim();
    }

    public static string? Extract(string markdown, string heading)
    {
        var sections = Parse(markdown);
        var start = Find(sections, heading);
        return start < 0 ? null : TextOf(sections, start);
    }

    /// <summary>Resolves several headings separated by ';' to sections in page order. The whole argument is tried as one heading first.</summary>
    public static SectionSelection ExtractMany(string markdown, string headings)
    {
        var sections = Parse(markdown);
        var whole = Find(sections, headings);
        if (whole >= 0)
        {
            return new SectionSelection(TextOf(sections, whole), []);
        }

        var starts = new SortedSet<int>();
        var notFound = new List<string>();
        foreach (var part in headings.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var start = Find(sections, part);
            if (start < 0)
            {
                notFound.Add(part);
            }
            else
            {
                starts.Add(start);
            }
        }

        if (starts.Count == 0 && notFound.Count == 0)
        {
            notFound.Add(headings.Trim());
        }

        var texts = new List<string>();
        var coveredUntil = -1;
        foreach (var start in starts.Where(start => start >= coveredUntil))
        {
            texts.Add(TextOf(sections, start));
            coveredUntil = EndOf(sections, start);
        }

        return new SectionSelection(texts.Count == 0 ? null : string.Join("\n\n", texts), notFound);
    }

    private static int Find(IReadOnlyList<DocSection> sections, string heading)
    {
        var wanted = PlainText(heading.Trim().TrimStart('#'));
        if (wanted.Length == 0)
        {
            return -1;
        }

        var contains = -1;
        var candidates = 0;
        for (var i = 0; i < sections.Count; i++)
        {
            if (sections[i].Level == 0)
            {
                continue;
            }

            var plain = PlainText(sections[i].Heading);
            if (string.Equals(plain, wanted, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }

            if (plain.Contains(wanted, StringComparison.OrdinalIgnoreCase))
            {
                contains = i;
                candidates++;
            }
        }

        return candidates == 1 ? contains : -1;
    }

    private static int EndOf(IReadOnlyList<DocSection> sections, int start)
    {
        var end = start + 1;
        while (end < sections.Count && sections[end].Level > sections[start].Level)
        {
            end++;
        }

        return end;
    }

    private static string TextOf(IReadOnlyList<DocSection> sections, int start)
    {
        var text = new StringBuilder(sections[start].Text);
        for (var i = start + 1; i < EndOf(sections, start); i++)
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
