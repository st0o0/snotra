using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Snotra.Parsing;

/// <summary>
/// Makes DocFX flavoured markdown readable as plain markdown: alert blockquotes get a bold label, a code include on a line
/// of its own becomes the code it selects when the included file is at hand and a one-line reference to the file otherwise,
/// cross-references become the text of the uid. Fenced code and inline code are left alone.
/// </summary>
internal static partial class DocfxMarkdown
{
    /// <param name="markdown">The page text.</param>
    /// <param name="readInclude">Returns the content of an included file by the path the page names it with, or null when it is not at hand.</param>
    public static string Convert(string markdown, Func<string, string?>? readInclude = null)
    {
        var builder = new StringBuilder(markdown.Length);
        var inFence = false;

        foreach (var line in MarkdownLines.Split(markdown))
        {
            if (builder.Length > 0)
            {
                builder.Append('\n');
            }

            if (MarkdownLines.ToggleFence(line, ref inFence) || inFence)
            {
                builder.Append(line);
                continue;
            }

            builder.Append(IncludedCode(line, readInclude) ?? ConvertInline(ConvertAlert(line)));
        }

        return builder.ToString();
    }

    private static string? IncludedCode(string line, Func<string, string?>? readInclude)
    {
        var trimmed = line.Trim();
        var match = readInclude is null ? Match.Empty : DocfxCodeIncludes.Reference().Match(trimmed);
        if (readInclude is null || !match.Success || match.Length != trimmed.Length)
        {
            return null;
        }

        var reference = match.Groups["path"].Value;
        var file = DocfxCodeIncludes.FileOf(reference);
        var content = readInclude(file);
        var snippet = content is null ? null : DocfxCodeIncludes.Snippet(content, reference);
        if (snippet is null)
        {
            return null;
        }

        var fence = snippet.Contains("```", StringComparison.Ordinal) ? "````" : "```";
        var language = DocfxCodeIncludes.Language(match.Groups["lang"].Success ? match.Groups["lang"].Value : null, file);
        return $"{fence}{language}\n{snippet}\n{fence}";
    }

    private static string ConvertAlert(string line)
    {
        var match = AlertLine().Match(line);
        if (!match.Success)
        {
            return line;
        }

        var kind = match.Groups["kind"].Value.ToLowerInvariant();
        var label = char.ToUpper(kind[0], CultureInfo.InvariantCulture) + kind[1..];
        return $"{match.Groups["prefix"].Value}**{label}**{match.Groups["rest"].Value}";
    }

    private static string ConvertInline(string line)
    {
        if (!line.Contains('[', StringComparison.Ordinal) && !line.Contains("<xref:", StringComparison.Ordinal))
        {
            return line;
        }

        line = XrefAutoLink().Replace(line, Uid);
        var parts = line.Split('`');
        for (var i = 0; i < parts.Length; i += 2)
        {
            parts[i] = ConvertText(parts[i]);
        }

        return string.Join('`', parts);
    }

    private static string ConvertText(string text)
    {
        text = DocfxCodeIncludes.Reference().Replace(text, match =>
        {
            var language = match.Groups["lang"].Success ? $" ({match.Groups["lang"].Value})" : string.Empty;
            return $"Code sample{language}: {match.Groups["path"].Value}";
        });
        text = FileInclude().Replace(text, match => $"Included file: {match.Groups["path"].Value}");
        return XrefLink().Replace(text, match => match.Groups["text"].Value.Length > 0 ? match.Groups["text"].Value : Uid(match));
    }

    private static string Uid(Match match) => Uri.UnescapeDataString(match.Groups["uid"].Value);

    [GeneratedRegex(@"^(?<prefix>\s*>\s*)\[!(?<kind>NOTE|TIP|WARNING|IMPORTANT|CAUTION)\](?<rest>.*)$", RegexOptions.IgnoreCase)]
    private static partial Regex AlertLine();

    [GeneratedRegex(@"\[!INCLUDE\s*\[[^\]]*\]\((?<path>[^)\s]+)\)\]", RegexOptions.IgnoreCase)]
    private static partial Regex FileInclude();

    [GeneratedRegex(@"\[(?<text>[^\]]*)\]\(xref:(?<uid>[^)\s?]+)(?:\?[^)]*)?\)", RegexOptions.IgnoreCase)]
    private static partial Regex XrefLink();

    [GeneratedRegex(@"<xref:(?<uid>[^>\s?]+)(?:\?[^>]*)?>", RegexOptions.IgnoreCase)]
    private static partial Regex XrefAutoLink();
}
