using System.Text.Json;
using Snotra.Models;

namespace Snotra.Parsing;

/// <summary>Reads one DocFX <c>toc.json</c>: pages with the hierarchy as section, and the nested tables of contents it names.</summary>
internal static class DocfxToc
{
    public const int MaxItemDepth = 16;
    public const string FileName = "toc.json";

    private const string SectionSeparator = " / ";

    public static DocfxTocContents Parse(string json, Uri site, string directory)
    {
        var pages = new List<PageEntry>();
        var nested = new List<string>();

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var items = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("items", out var property) ? property : root;
            if (items.ValueKind == JsonValueKind.Array)
            {
                Walk(items, site, directory, null, 0, pages, nested);
            }
        }
        catch (JsonException)
        {
            return new DocfxTocContents([], []);
        }

        return new DocfxTocContents(pages, nested);
    }

    /// <summary>The directory a table of contents lives in, as a site path prefix ("" for the root, "/articles/" for articles/toc.json).</summary>
    public static string DirectoryOf(string tocPath)
    {
        var slash = tocPath.LastIndexOf('/');
        return slash < 0 ? string.Empty : tocPath[..(slash + 1)];
    }

    private static void Walk(
        JsonElement items,
        Uri site,
        string directory,
        string? section,
        int depth,
        List<PageEntry> pages,
        List<string> nested)
    {
        foreach (var item in items.EnumerateArray())
        {
            // Items DocFX generated from code carry a type and have no markdown source.
            if (item.ValueKind != JsonValueKind.Object || item.TryGetProperty("type", out _))
            {
                continue;
            }

            var name = Text(item, "name") ?? string.Empty;
            var href = Text(item, "href");
            var tocHref = Text(item, "tocHref");

            AddNested(site, directory, tocHref, nested);
            if (href is not null && IsTocFile(href))
            {
                AddNested(site, directory, href, nested);
            }
            else if (href is not null)
            {
                AddPage(site, directory, name, href, section, pages);
            }

            if (depth < MaxItemDepth && item.TryGetProperty("items", out var children) && children.ValueKind == JsonValueKind.Array)
            {
                var childSection = name.Length == 0 ? section : section is null ? name : section + SectionSeparator + name;
                Walk(children, site, directory, childSection, depth + 1, pages, nested);
            }
        }
    }

    private static void AddPage(Uri site, string directory, string name, string href, string? section, List<PageEntry> pages)
    {
        var path = SitePaths.Resolve(site, directory, href);
        if (path is null || !IsPage(path))
        {
            return;
        }

        var title = name.Length == 0 ? path[(path.LastIndexOf('/') + 1)..] : name;
        pages.Add(new PageEntry(title, path, null, section));
    }

    private static void AddNested(Uri site, string directory, string? tocHref, List<string> nested)
    {
        if (tocHref is null)
        {
            return;
        }

        var path = SitePaths.Resolve(site, directory, tocHref);
        if (path is null)
        {
            return;
        }

        var json = DirectoryOf(path) + FileName;
        if (!nested.Contains(json, StringComparer.Ordinal))
        {
            nested.Add(json);
        }
    }

    private static bool IsTocFile(string href)
    {
        var name = href.Trim().Split('/')[^1];
        return name.StartsWith("toc.", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPage(string path) =>
        path.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".md", StringComparison.OrdinalIgnoreCase);

    private static string? Text(JsonElement item, string property) =>
        item.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()
            : null;
}
