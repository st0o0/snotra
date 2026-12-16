using System.Globalization;
using System.Text.RegularExpressions;

namespace Snotra.Parsing;

/// <summary>
/// DocFX code includes (<c>[!code-csharp[title](path?name=region)]</c>): which files a page includes, and the part of a
/// file a reference selects. A reference names a whole file, a named region (<c>?name=</c>), or lines (<c>#L5-L9</c>,
/// <c>?start=5&amp;end=9</c>).
/// </summary>
internal static partial class DocfxCodeIncludes
{
    [GeneratedRegex(@"\[!code(?:-(?<lang>[\w+#-]+))?\[[^\]]*\]\((?<path>[^)\s]+)(?:\s+""[^""]*"")?\)\]", RegexOptions.IgnoreCase)]
    internal static partial Regex Reference();

    [GeneratedRegex(@"^#L(?<start>\d+)(?:-L?(?<end>\d+))?$", RegexOptions.IgnoreCase)]
    private static partial Regex LineFragment();

    [GeneratedRegex(@"^\s*#region\s+(?<name>.+?)\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex RegionStart();

    [GeneratedRegex(@"^\s*#endregion\b", RegexOptions.IgnoreCase)]
    private static partial Regex RegionEnd();

    [GeneratedRegex(@"^\s*(?://|#|<!--)\s*<(?<close>/)?(?<name>[\w.-]+)>\s*(?:-->)?\s*$")]
    private static partial Regex Tag();

    private static readonly Dictionary<string, string> _languages = new(StringComparer.OrdinalIgnoreCase)
    {
        [".cs"] = "csharp",
        [".fs"] = "fsharp",
        [".vb"] = "vb",
        [".conf"] = "hocon",
        [".hocon"] = "hocon",
        [".json"] = "json",
        [".xml"] = "xml",
        [".csproj"] = "xml",
        [".yml"] = "yaml",
        [".yaml"] = "yaml",
        [".ps1"] = "powershell",
        [".sh"] = "bash",
    };

    /// <summary>The file of every code include outside fenced code, without the part that selects a region or lines.</summary>
    public static IReadOnlyList<string> Files(string markdown)
    {
        var files = new List<string>();
        var inFence = false;
        foreach (var line in MarkdownLines.Split(markdown))
        {
            if (MarkdownLines.ToggleFence(line, ref inFence) || inFence)
            {
                continue;
            }

            foreach (Match match in Reference().Matches(line))
            {
                var file = FileOf(match.Groups["path"].Value);
                if (file.Length > 0 && !files.Contains(file, StringComparer.Ordinal))
                {
                    files.Add(file);
                }
            }
        }

        return files;
    }

    /// <summary>The path of a reference without its query and fragment.</summary>
    public static string FileOf(string reference)
    {
        var cut = reference.IndexOfAny(['?', '#']);
        return cut < 0 ? reference : reference[..cut];
    }

    /// <summary>The language of the fence: the one the include names, else the one the file extension stands for, else none.</summary>
    public static string Language(string? named, string file)
    {
        if (!string.IsNullOrEmpty(named))
        {
            return named.ToLowerInvariant();
        }

        var dot = file.LastIndexOf('.');
        return dot >= 0 && _languages.TryGetValue(file[dot..], out var language) ? language : string.Empty;
    }

    /// <summary>The part of <paramref name="content"/> a reference selects, without common indentation; null when it selects nothing.</summary>
    public static string? Snippet(string content, string reference)
    {
        var lines = MarkdownLines.Split(content).ToList();
        var selector = reference[FileOf(reference).Length..];
        IReadOnlyList<string>? selected;
        if (selector.Length == 0)
        {
            selected = lines;
        }
        else if (selector[0] == '#')
        {
            var fragment = LineFragment().Match(selector);
            selected = fragment.Success
                ? Range(lines, Number(fragment.Groups["start"].Value), fragment.Groups["end"].Success ? Number(fragment.Groups["end"].Value) : Number(fragment.Groups["start"].Value))
                : null;
        }
        else
        {
            var query = Query(selector);
            if (query.TryGetValue("name", out var name))
            {
                selected = Region(lines, name);
            }
            else if (query.TryGetValue("start", out var start) && query.TryGetValue("end", out var end) && Number(start) > 0 && Number(end) > 0)
            {
                selected = Range(lines, Number(start), Number(end));
            }
            else
            {
                selected = null;
            }
        }

        if (selected is null)
        {
            return null;
        }

        var text = string.Join('\n', Dedent(selected.Where(l => !IsMarker(l)).ToList())).Trim('\n');
        return text.Length == 0 ? null : text;
    }

    private static List<string>? Region(List<string> lines, string name)
    {
        for (var i = 0; i < lines.Count; i++)
        {
            var region = RegionStart().Match(lines[i]);
            if (region.Success && string.Equals(region.Groups["name"].Value, name, StringComparison.OrdinalIgnoreCase))
            {
                return UntilRegionEnd(lines, i + 1);
            }

            var tag = Tag().Match(lines[i]);
            if (tag.Success && !tag.Groups["close"].Success && string.Equals(tag.Groups["name"].Value, name, StringComparison.OrdinalIgnoreCase))
            {
                return UntilTagEnd(lines, i + 1, name);
            }
        }

        return null;
    }

    private static List<string> UntilRegionEnd(List<string> lines, int start)
    {
        var depth = 1;
        var selected = new List<string>();
        for (var i = start; i < lines.Count; i++)
        {
            if (RegionStart().IsMatch(lines[i]))
            {
                depth++;
            }
            else if (RegionEnd().IsMatch(lines[i]) && --depth == 0)
            {
                break;
            }

            selected.Add(lines[i]);
        }

        return selected;
    }

    private static List<string> UntilTagEnd(List<string> lines, int start, string name)
    {
        var selected = new List<string>();
        for (var i = start; i < lines.Count; i++)
        {
            var tag = Tag().Match(lines[i]);
            if (tag.Success && tag.Groups["close"].Success && string.Equals(tag.Groups["name"].Value, name, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            selected.Add(lines[i]);
        }

        return selected;
    }

    private static List<string>? Range(List<string> lines, int start, int end) =>
        start < 1 || end < start || start > lines.Count ? null : lines.GetRange(start - 1, Math.Min(end, lines.Count) - start + 1);

    private static bool IsMarker(string line) => RegionStart().IsMatch(line) || RegionEnd().IsMatch(line) || Tag().IsMatch(line);

    private static List<string> Dedent(List<string> lines)
    {
        var indent = lines.Where(l => l.Trim().Length > 0).Select(l => l.Length - l.TrimStart(' ', '\t').Length).DefaultIfEmpty(0).Min();
        return [.. lines.Select(l => l.Trim().Length == 0 ? string.Empty : l[indent..].TrimEnd())];
    }

    private static Dictionary<string, string> Query(string selector)
    {
        var query = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var end = selector.IndexOf('#', StringComparison.Ordinal);
        foreach (var pair in (end < 0 ? selector : selector[..end]).TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var equals = pair.IndexOf('=', StringComparison.Ordinal);
            if (equals > 0)
            {
                query[pair[..equals]] = Uri.UnescapeDataString(pair[(equals + 1)..]);
            }
        }

        return query;
    }

    private static int Number(string text) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0;
}
