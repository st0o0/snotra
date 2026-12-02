using System.Text.Json;
using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Parsing;

/// <summary>Reads the optional index of an on-demand source: a <c>toc.json</c> with <c>toc_title</c>, <c>href</c> and nested <c>children</c>.</summary>
internal static class NegotiatedIndex
{
    public const int MaxDepth = 16;

    private const string SectionSeparator = " / ";

    public static IReadOnlyList<PageEntry> Parse(string json, Uri source, Uri indexUrl)
    {
        var pages = new List<PageEntry>();
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var items = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("items", out var property) ? property : root;
            if (items.ValueKind == JsonValueKind.Array)
            {
                Walk(items, source, indexUrl, null, 0, pages, new HashSet<string>(StringComparer.Ordinal));
            }
        }
        catch (JsonException)
        {
            return [];
        }

        return pages;
    }

    private static void Walk(
        JsonElement items,
        Uri source,
        Uri indexUrl,
        string? section,
        int depth,
        List<PageEntry> pages,
        HashSet<string> seen)
    {
        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var title = Text(item, "toc_title") ?? string.Empty;
            var path = PathOf(Text(item, "href"), source, indexUrl);
            if (path is not null && seen.Add(path))
            {
                pages.Add(new PageEntry(title.Length == 0 ? path : title, path, null, section));
            }

            if (depth < MaxDepth && item.TryGetProperty("children", out var children) && children.ValueKind == JsonValueKind.Array)
            {
                var childSection = title.Length == 0 ? section : section is null ? title : section + SectionSeparator + title;
                Walk(children, source, indexUrl, childSection, depth + 1, pages, seen);
            }
        }
    }

    private static string? PathOf(string? href, Uri source, Uri indexUrl)
    {
        if (href is null || !Uri.TryCreate(indexUrl, href, out var resolved)
            || (resolved.Scheme != Uri.UriSchemeHttp && resolved.Scheme != Uri.UriSchemeHttps))
        {
            return null;
        }

        var path = SourceUrls.RelativePath(source, resolved);
        return path is null || path.Length <= 1 ? null : path;
    }

    private static string? Text(JsonElement item, string property) =>
        item.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()
            : null;
}
