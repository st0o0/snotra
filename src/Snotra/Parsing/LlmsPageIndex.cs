using System.Text.RegularExpressions;
using Snotra.Models;

namespace Snotra.Parsing;

internal static partial class LlmsPageIndex
{
    public static IReadOnlyList<PageEntry> Parse(string index)
    {
        var pages = new List<PageEntry>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        string? section = null;

        foreach (var line in MarkdownLines.Split(index))
        {
            var heading = SectionHeading().Match(line);
            if (heading.Success)
            {
                section = heading.Groups["title"].Value.Trim();
                continue;
            }

            var link = PageLink().Match(line);
            if (!link.Success || !seen.Add(link.Groups["path"].Value))
            {
                continue;
            }

            var description = link.Groups["description"].Value.Trim();
            pages.Add(new PageEntry(
                link.Groups["title"].Value.Trim(),
                link.Groups["path"].Value,
                description.Length == 0 ? null : description,
                section));
        }

        return pages;
    }

    /// <summary>Every site-relative markdown link anywhere in the index, not only list items: these are the pages to mirror.</summary>
    public static IReadOnlyList<string> MirrorPaths(string index)
    {
        var paths = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in AnyPageLink().Matches(index))
        {
            var path = match.Groups["path"].Value;
            if (seen.Add(path))
            {
                paths.Add(path);
            }
        }

        return paths;
    }

    [GeneratedRegex(@"^#{2,6}\s+(?<title>.+?)(?:\s+#+)?\s*$")]
    private static partial Regex SectionHeading();

    [GeneratedRegex(@"^\s*[-*+]\s+\[(?<title>[^\]]+)\]\((?<path>/[^)\s#?]+\.md)(?:[#?][^)]*)?\)(?:\s*:\s*(?<description>.*))?$")]
    private static partial Regex PageLink();

    [GeneratedRegex(@"\[(?<title>[^\]]+)\]\((?<path>/[^)\s#?]+\.md)(?:[#?][^)]*)?\)")]
    private static partial Regex AnyPageLink();
}
