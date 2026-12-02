using System.Text;

namespace Snotra.Parsing.Html;

/// <summary>Writes the inline content of a page as markdown: text, emphasis, code spans, links and images.</summary>
internal sealed class HtmlInline
{
    private readonly Uri? _pageUrl;
    private int _linkDepth;

    public HtmlInline(Uri? pageUrl)
    {
        _pageUrl = pageUrl;
    }

    /// <summary>The text content of an element with its code and layout characters kept, as inside a code block.</summary>
    public static string RawText(HtmlNode? node)
    {
        if (node is null)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        AppendRaw(node, builder);
        return builder.ToString();
    }

    public string Text(HtmlNode node)
    {
        var builder = new StringBuilder();
        foreach (var child in node.Children)
        {
            Write(child, builder);
        }

        return builder.ToString();
    }

    public void Write(HtmlNode node, StringBuilder builder)
    {
        if (node.IsText)
        {
            HtmlText.Append(builder, node.Text, escapeBracket: _linkDepth > 0);
            return;
        }

        if (HtmlNoise.IsRemoved(node))
        {
            return;
        }

        switch (node.Tag)
        {
            case "br":
                LineBreak(builder);
                break;
            case "code" or "kbd" or "samp" or "tt" or "pre":
                CodeSpan(node, builder);
                break;
            case "strong" or "b":
                Wrap(node, builder, "**", "**");
                break;
            case "em" or "i":
                Wrap(node, builder, "*", "*");
                break;
            case "a":
                Link(node, builder);
                break;
            case "img":
                Image(node, builder);
                break;
            default:
                Container(node, builder);
                break;
        }
    }

    private static void AppendRaw(HtmlNode node, StringBuilder builder)
    {
        foreach (var child in node.Children)
        {
            if (child.IsText)
            {
                builder.Append(child.Text);
            }
            else if (child.Tag == "br")
            {
                builder.Append('\n');
            }
            else if (!HtmlNoise.IsRemoved(child))
            {
                AppendRaw(child, builder);
            }
        }
    }

    private static void LineBreak(StringBuilder builder)
    {
        while (builder.Length > 0 && builder[^1] == ' ')
        {
            builder.Length--;
        }

        if (builder.Length > 0 && builder[^1] != '\n')
        {
            builder.Append("  \n");
        }
    }

    private static void CodeSpan(HtmlNode node, StringBuilder builder)
    {
        var text = HtmlText.Collapse(RawText(node));
        if (text.Length == 0)
        {
            return;
        }

        var tick = text.Contains('`') ? "``" : "`";
        var pad = text[0] == '`' || text[^1] == '`' ? " " : string.Empty;
        builder.Append(tick).Append(pad).Append(text).Append(pad).Append(tick);
    }

    private void Container(HtmlNode node, StringBuilder builder)
    {
        var block = HtmlElements.IsBlock(node.Tag);
        if (block && !HtmlText.EndsOpen(builder))
        {
            builder.Append(' ');
        }

        foreach (var child in node.Children)
        {
            Write(child, builder);
        }

        if (block && !HtmlText.EndsOpen(builder))
        {
            builder.Append(' ');
        }
    }

    private void Link(HtmlNode node, StringBuilder builder)
    {
        var url = Resolve(node.Attribute("href"));
        if (url is null)
        {
            foreach (var child in node.Children)
            {
                Write(child, builder);
            }

            return;
        }

        _linkDepth++;
        try
        {
            Wrap(node, builder, "[", $"]({url})", singleLine: true);
        }
        finally
        {
            _linkDepth--;
        }
    }

    private void Image(HtmlNode node, StringBuilder builder)
    {
        var alt = HtmlText.Collapse(node.Attribute("alt") ?? string.Empty);
        var source = Resolve(node.Attribute("src") ?? node.Attribute("data-src"));
        if (alt.Length == 0 || source is null)
        {
            return;
        }

        builder.Append("![").Append(alt.Replace("]", "\\]", StringComparison.Ordinal)).Append("](").Append(source).Append(')');
    }

    // Emphasis and links must hug their text, so the spaces around it move outside the markers.
    private void Wrap(HtmlNode node, StringBuilder builder, string open, string close, bool singleLine = false)
    {
        var start = builder.Length;
        foreach (var child in node.Children)
        {
            Write(child, builder);
        }

        var span = builder.ToString(start, builder.Length - start);
        builder.Length = start;
        var core = HtmlText.Trim(span);
        if (core.Length == 0)
        {
            if (span.Length > 0 && !HtmlText.EndsOpen(builder))
            {
                builder.Append(' ');
            }

            return;
        }

        if (singleLine)
        {
            core = HtmlText.Collapse(core);
        }

        if (span[0] == ' ' && !HtmlText.EndsOpen(builder))
        {
            builder.Append(' ');
        }

        builder.Append(open).Append(core).Append(close);
        if (span[^1] is ' ' or '\n')
        {
            builder.Append(' ');
        }
    }

    private string? Resolve(string? href)
    {
        var text = href?.Trim();
        if (string.IsNullOrEmpty(text) || text[0] == '#')
        {
            return null;
        }

        var found = _pageUrl is null
            ? Uri.TryCreate(text, UriKind.Absolute, out var absolute) ? absolute : null
            : Uri.TryCreate(_pageUrl, text, out var relative) ? relative : null;
        if (found is null || (found.Scheme != Uri.UriSchemeHttp && found.Scheme != Uri.UriSchemeHttps))
        {
            return null;
        }

        return found.AbsoluteUri.Replace("(", "%28", StringComparison.Ordinal).Replace(")", "%29", StringComparison.Ordinal);
    }
}
