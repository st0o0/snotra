namespace Snotra.Sources;

/// <summary>Answers where a URL lies relative to a source's base URL, on path segments rather than on string prefixes.</summary>
internal static class SourceUrls
{
    /// <summary>The path of <paramref name="url"/> below <paramref name="baseUrl"/> with a leading slash, without query or fragment; null when the URL is not inside the base.</summary>
    public static string? RelativePath(Uri baseUrl, Uri url)
    {
        if (!string.Equals(baseUrl.Scheme, url.Scheme, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(baseUrl.Authority, url.Authority, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var basePath = baseUrl.AbsolutePath.TrimEnd('/');
        var path = url.AbsolutePath;
        if (basePath.Length == 0)
        {
            return path;
        }

        if (!path.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var rest = path[basePath.Length..];
        return rest.Length == 0 ? "/" : rest[0] == '/' ? rest : null;
    }

    public static bool IsAbsoluteHttp(string text, out Uri url) =>
        Uri.TryCreate(text, UriKind.Absolute, out url!) && (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps);
}
