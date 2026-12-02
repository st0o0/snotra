namespace Snotra.Parsing.Html;

/// <summary>
/// Turns an HTML page into markdown for the cache: the main content only, with absolute links and the document title
/// as first heading when the content has none.
/// </summary>
internal static class HtmlToMarkdown
{
    private static readonly string[] _contentRoots = ["main", "article", "body"];

    public static string Convert(string html, Uri? pageUrl = null)
    {
        var document = HtmlTree.Parse(html);
        var walker = new HtmlWalker(new HtmlInline(pageUrl));
        var body = string.Empty;
        foreach (var root in ContentRoots(document))
        {
            body = walker.Write([root]);
            if (body.Length > 0)
            {
                break;
            }
        }

        if (!walker.HasTitle)
        {
            var title = HtmlText.Collapse(HtmlInline.RawText(Find(document, "title", includeRemoved: true)));
            if (title.Length > 0)
            {
                body = body.Length > 0 ? $"# {title}\n\n{body}" : $"# {title}";
            }
        }

        return body.Length == 0 ? string.Empty : body + "\n";
    }

    // The first main, else the first article, else the body; a candidate that holds no text falls through to the next.
    private static IEnumerable<HtmlNode> ContentRoots(HtmlNode document)
    {
        foreach (var tag in _contentRoots)
        {
            if (Find(document, tag) is { } root)
            {
                yield return root;
            }
        }

        yield return document;
    }

    private static HtmlNode? Find(HtmlNode node, string tag, bool includeRemoved = false)
    {
        foreach (var child in node.Children)
        {
            if (child.IsText)
            {
                continue;
            }

            if (child.Tag == tag)
            {
                return child;
            }

            if (!includeRemoved && HtmlNoise.IsRemoved(child))
            {
                continue;
            }

            if (Find(child, tag, includeRemoved) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
