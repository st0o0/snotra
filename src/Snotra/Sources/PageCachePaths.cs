using System.Text;

namespace Snotra.Sources;

/// <summary>Names the cache file of a page that is stored as markdown whatever its address looked like.</summary>
internal static class PageCachePaths
{
    private const string IndexFile = "index.md";

    /// <summary>
    /// <c>pages/&lt;path&gt;.md</c>, or <c>pages/&lt;path&gt;/index.md</c> for a path with a trailing slash, so a page and the pages
    /// below it never need the same name. Characters Windows does not allow in file names are percent-encoded.
    /// </summary>
    public static string? Markdown(string? normalizedPath)
    {
        if (normalizedPath is null)
        {
            return null;
        }

        var trimmed = Encode(normalizedPath.Trim('/'));
        var file = normalizedPath.EndsWith('/')
            ? trimmed.Length == 0 ? IndexFile : $"{trimmed}/{IndexFile}"
            : trimmed.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ? trimmed : $"{trimmed}.md";
        return $"{SourceStore.PagesDirectoryName}/{file}";
    }

    private static string Encode(string path)
    {
        var builder = new StringBuilder(path.Length);
        foreach (var character in path)
        {
            if (character is '<' or '>' or ':' or '"' or '|' or '*')
            {
                builder.Append('%').Append(((int)character).ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
            }
            else
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }
}
