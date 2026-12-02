using Snotra.Sources;

namespace Snotra.Parsing;

internal static class SitePaths
{
    /// <summary>
    /// Resolves an index link against the site-relative directory of the index that holds it. The result has a leading
    /// slash and no query or fragment; null when the link is empty, leaves the source or points to another site.
    /// </summary>
    public static string? Resolve(Uri sourceBase, string directory, string href)
    {
        var text = href.Trim();
        var cut = text.IndexOfAny(['?', '#']);
        if (cut >= 0)
        {
            text = text[..cut];
        }

        if (text.Length == 0)
        {
            return null;
        }

        if (text.Contains(':', StringComparison.Ordinal) || text.StartsWith("//", StringComparison.Ordinal))
        {
            return SourceUrls.IsAbsoluteHttp(text, out var absolute) ? SourceUrls.RelativePath(sourceBase, absolute) : null;
        }

        return Combine(text.StartsWith('/') ? string.Empty : directory, text);
    }

    private static string? Combine(string directory, string relative)
    {
        var segments = new List<string>();
        foreach (var segment in (directory + relative).Replace('\\', '/').Split('/'))
        {
            if (segment.Length == 0 || segment == ".")
            {
                continue;
            }

            if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    return null;
                }

                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(segment);
        }

        var path = "/" + string.Join('/', segments);
        return relative.EndsWith('/') && segments.Count > 0 ? path + "/" : path;
    }
}
