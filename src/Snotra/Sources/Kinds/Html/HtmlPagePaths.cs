using Snotra.Parsing;

namespace Snotra.Sources.Kinds.Html;

/// <summary>Page addresses of a mirrored website: a canonical site path with a leading slash, so one page has one name.</summary>
internal static class HtmlPagePaths
{
    /// <summary>The canonical path of a page, <c>/</c> for the home page; null when it leaves the site.</summary>
    public static string? Normalize(string path)
    {
        var text = path.Trim();
        var cut = text.IndexOfAny(['?', '#']);
        if (cut >= 0)
        {
            text = text[..cut];
        }

        text = "/" + text.Replace('\\', '/').TrimStart('/');
        if (text.Split('/').Contains(".."))
        {
            return null;
        }

        return Uri.TryCreate("http://page.invalid" + text, UriKind.Absolute, out var url) ? url.AbsolutePath : null;
    }

    /// <summary>The page a link or a configured entry names, relative to the source; null when it points outside the source.</summary>
    public static string? FromLink(Uri sourceBase, string href)
    {
        var path = SitePaths.Resolve(sourceBase, string.Empty, href);
        return path is null ? null : Normalize(path);
    }

    public static Uri RemoteUrl(Uri sourceBase, string normalizedPath) =>
        ConditionalFetcher.Resolve(sourceBase, normalizedPath.TrimStart('/'));
}
