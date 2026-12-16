using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Snotra.Models;

namespace Snotra.Parsing;

internal static partial class MarkdownSections
{
    /// <summary>A requested section that is longer than this with its sub-sections is returned without them.</summary>
    internal const int WholeSectionLimit = 6000;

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
        return start < 0 ? null : Select(sections, start, new SortedSet<int> { start }).Text;
    }

    /// <summary>Resolves several headings separated by ';' to sections in page order. The whole argument is tried as one heading first.</summary>
    public static SectionSelection ExtractMany(string markdown, string headings)
    {
        var sections = Parse(markdown);
        var whole = Find(sections, headings);
        if (whole >= 0)
        {
            return new SectionSelection(Select(sections, whole, new SortedSet<int> { whole }).Text, []);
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
            var selected = Select(sections, start, starts);
            texts.Add(selected.Text);
            coveredUntil = selected.CoveredUntil;
        }

        return new SectionSelection(texts.Count == 0 ? null : string.Join("\n\n", texts), notFound);
    }

    /// <summary>
    /// The text returned for one requested section: with its sub-sections when the whole is at most <see cref="WholeSectionLimit"/>,
    /// otherwise its own text and a list of the direct sub-sections that were not requested themselves, each with its size.
    /// </summary>
    private static (string Text, int CoveredUntil) Select(IReadOnlyList<DocSection> sections, int start, SortedSet<int> requested)
    {
        var end = EndOf(sections, start);
        var whole = TextOf(sections, start);
        if (end == start + 1 || whole.Length <= WholeSectionLimit)
        {
            return (whole, end);
        }

        var text = new StringBuilder(sections[start].Text);
        var listed = DirectSubsections(sections, start, end).Where(child => !requested.Contains(child)).ToList();
        if (listed.Count > 0)
        {
            text.Append(CultureInfo.InvariantCulture, $"\n\nSub-sections of '{PlainText(sections[start].Heading)}' not included (pass a name as heading to read it):");
            foreach (var child in listed)
            {
                text.Append(CultureInfo.InvariantCulture, $"\n- {PlainText(sections[child].Heading)} ({TextOf(sections, child).Length} chars)");
            }
        }

        return (text.ToString(), start + 1);
    }

    private static IEnumerable<int> DirectSubsections(IReadOnlyList<DocSection> sections, int start, int end)
    {
        for (var child = start + 1; child < end; child = EndOf(sections, child))
        {
            yield return child;
        }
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
