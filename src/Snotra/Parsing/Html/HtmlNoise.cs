namespace Snotra.Parsing.Html;

/// <summary>
/// What the converter leaves out and what it treats as a callout, as data. Everything here is generic: tags and class
/// names that documentation generators and wikis use for page chrome, never the name of a site. Add a line here to
/// teach the converter another generator.
/// </summary>
internal static class HtmlNoise
{
    /// <summary>Elements that never hold page content.</summary>
    private static readonly HashSet<string> _removedTags = new(StringComparer.Ordinal)
    {
        "nav", "header", "footer", "aside", "script", "style", "noscript", "svg", "form",
        "template", "button", "iframe", "canvas", "select", "head"
    };

    /// <summary>ARIA landmarks that mark page chrome whatever the element is.</summary>
    private static readonly HashSet<string> _removedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "navigation", "banner", "contentinfo", "complementary", "search"
    };

    /// <summary>
    /// Class names of page chrome in common generators: skip links, breadcrumbs, tables of contents, edit links,
    /// heading anchors, reference markers, navigation boxes and category lists. A rule with a tag only applies to
    /// that tag, for names that are too common to remove everywhere.
    /// </summary>
    private static readonly (string? Tag, string Class)[] _noiseClasses =
    [
        (null, "skip-link"), (null, "skip-to-content"), (null, "skip-to-main"), (null, "vpskiplink"), (null, "mw-jump-link"),
        (null, "breadcrumb"), (null, "breadcrumbs"),
        (null, "toc"), (null, "table-of-contents"), (null, "sideaffix"),
        (null, "mw-editsection"), (null, "edit-link"), (null, "edit-section"),
        (null, "header-anchor"), (null, "headerlink"), (null, "anchorjs-link"), (null, "hash-link"),
        ("sup", "reference"), ("sup", "inline-template"), (null, "mw-cite-backlink"),
        (null, "navbox"), (null, "catlinks"), (null, "printfooter"),
        ("span", "lang")
    ];

    /// <summary>Class names of a callout block: the element holds an optional title element and the body.</summary>
    private static readonly string[] _calloutClasses = ["alert", "admonition", "custom-block", "callout", "markdown-alert"];

    /// <summary>Class names that mark a callout only when it starts with a title, so a plain note box is not mistaken for one.</summary>
    private static readonly string[] _labelledCalloutClasses = ["note", "tip", "warning", "important", "caution", "danger", "info"];

    public static bool IsRemoved(HtmlNode node)
    {
        if (node.Tag is not { } tag)
        {
            return false;
        }

        if (_removedTags.Contains(tag)
            || node.Has("hidden")
            || string.Equals(node.Attribute("aria-hidden"), "true", StringComparison.OrdinalIgnoreCase)
            || (node.Attribute("role") is { } role && _removedRoles.Contains(role)))
        {
            return true;
        }

        foreach (var (noiseTag, name) in _noiseClasses)
        {
            if ((noiseTag is null || noiseTag == tag) && node.HasClass(name))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>True when <paramref name="node"/> is a callout; <paramref name="title"/> is its title element, null when it has none.</summary>
    public static bool IsCallout(HtmlNode node, out HtmlNode? title)
    {
        title = null;
        if (node.Tag is null)
        {
            return false;
        }

        var plain = _calloutClasses.Any(node.HasClass);
        var labelled = _labelledCalloutClasses.Any(node.HasClass);
        if (!plain && !labelled)
        {
            return false;
        }

        title = FindTitle(node);
        return plain || title is not null;
    }

    private static HtmlNode? FindTitle(HtmlNode callout)
    {
        var first = callout.Children.FirstOrDefault(c => !c.IsText || c.Text.Trim().Length > 0);
        return first is { IsText: false } && IsTitle(first) ? first : null;
    }

    private static bool IsTitle(HtmlNode node) =>
        node.Tag is "h1" or "h2" or "h3" or "h4" or "h5" or "h6" or "summary"
        || node.Classes.Any(c => c.Equals("title", StringComparison.OrdinalIgnoreCase) || c.EndsWith("-title", StringComparison.OrdinalIgnoreCase));
}
