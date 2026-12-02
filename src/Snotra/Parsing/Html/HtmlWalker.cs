using System.Text;

namespace Snotra.Parsing.Html;

/// <summary>Writes the block structure of a page as markdown: headings, paragraphs, lists, code, tables, quotes and callouts.</summary>
internal sealed class HtmlWalker
{
    private readonly HtmlInline _inline;

    public HtmlWalker(HtmlInline inline)
    {
        _inline = inline;
    }

    /// <summary>True once a first-level heading was written.</summary>
    public bool HasTitle { get; private set; }

    public string Write(IEnumerable<HtmlNode> nodes) => Join(Blocks(nodes), "\n\n");

    private static string Join(List<Piece> pieces, string separator)
    {
        var builder = new StringBuilder();
        for (var i = 0; i < pieces.Count; i++)
        {
            builder.Append(i == 0 ? string.Empty : separator).Append(pieces[i].Text);
        }

        return builder.ToString();
    }

    // Inside a list item a nested list follows the item's text directly.
    private static string JoinTight(List<Piece> pieces)
    {
        var builder = new StringBuilder();
        for (var i = 0; i < pieces.Count; i++)
        {
            builder.Append(i == 0 ? string.Empty : pieces[i].IsList ? "\n" : "\n\n").Append(pieces[i].Text);
        }

        return builder.ToString();
    }

    private static void Flush(StringBuilder inline, List<Piece> pieces)
    {
        var text = HtmlText.Trim(inline.ToString());
        inline.Clear();
        if (text.Length > 0)
        {
            pieces.Add(new Piece(text, false));
        }
    }

    private List<Piece> Blocks(IEnumerable<HtmlNode> nodes)
    {
        var pieces = new List<Piece>();
        var inline = new StringBuilder();
        foreach (var node in nodes)
        {
            if (!node.IsText && HtmlNoise.IsRemoved(node))
            {
                continue;
            }

            if (HtmlElements.IsBlock(node.Tag))
            {
                Flush(inline, pieces);
                Block(node, pieces);
            }
            else
            {
                _inline.Write(node, inline);
            }
        }

        Flush(inline, pieces);
        return pieces;
    }

    private void Block(HtmlNode node, List<Piece> pieces)
    {
        if (HtmlNoise.IsCallout(node, out var title))
        {
            Callout(node, title, pieces);
            return;
        }

        switch (node.Tag)
        {
            case { } tag when HtmlElements.IsHeading(tag):
                Heading(node, tag, pieces);
                break;
            case "hr":
                pieces.Add(new Piece("---", false));
                break;
            case "pre":
                CodeBlock(node, pieces);
                break;
            case "ul" or "ol":
                List(node, pieces);
                break;
            case "table":
                if (HtmlTable.Write(node, _inline) is { } table)
                {
                    pieces.Add(new Piece(table, false));
                }

                break;
            case "blockquote":
                Quote(node, pieces);
                break;
            default:
                pieces.AddRange(Blocks(node.Children));
                break;
        }
    }

    // An unclosed heading swallows what follows: only its first piece is the heading, the rest stays body text.
    private void Heading(HtmlNode node, string tag, List<Piece> pieces)
    {
        var parts = Blocks(node.Children);
        if (parts.Count == 0)
        {
            return;
        }

        var text = HtmlText.Collapse(parts[0].Text);
        if (text.Length > 0)
        {
            HasTitle |= tag == "h1";
            pieces.Add(new Piece($"{new string('#', tag[1] - '0')} {text}", false));
        }

        pieces.AddRange(parts.Skip(1));
    }

    private void Callout(HtmlNode node, HtmlNode? title, List<Piece> pieces)
    {
        if (title is not null)
        {
            var label = HtmlText.Collapse(_inline.Text(title));
            if (label.Length > 0)
            {
                pieces.Add(new Piece($"**{label}**", false));
            }
        }

        pieces.AddRange(Blocks(node.Children.Where(c => c != title)));
    }

    private static void CodeBlock(HtmlNode pre, List<Piece> pieces)
    {
        var code = HtmlInline.RawText(pre).Replace("\r\n", "\n", StringComparison.Ordinal).TrimStart('\n').TrimEnd();
        if (code.Trim().Length == 0)
        {
            return;
        }

        var fence = "```";
        while (code.Contains(fence, StringComparison.Ordinal))
        {
            fence += "`";
        }

        pieces.Add(new Piece($"{fence}{CodeLanguage.Of(pre)}\n{code}\n{fence}", false));
    }

    private void Quote(HtmlNode node, List<Piece> pieces)
    {
        var inner = Join(Blocks(node.Children), "\n\n");
        if (inner.Length == 0)
        {
            return;
        }

        var builder = new StringBuilder();
        foreach (var line in inner.Split('\n'))
        {
            builder.Append(line.Length == 0 ? ">" : $"> {line}").Append('\n');
        }

        pieces.Add(new Piece(builder.ToString().TrimEnd('\n'), false));
    }

    private void List(HtmlNode list, List<Piece> pieces)
    {
        var ordered = list.Tag == "ol";
        var number = ordered && int.TryParse(list.Attribute("start"), out var start) ? start : 1;
        var builder = new StringBuilder();
        foreach (var item in ListItems(list))
        {
            var body = JoinTight(Blocks(item));
            if (body.Length == 0)
            {
                continue;
            }

            var marker = ordered ? $"{number++}. " : "- ";
            builder.Append(builder.Length > 0 ? "\n" : string.Empty);
            var first = true;
            foreach (var line in body.Split('\n'))
            {
                if (first)
                {
                    builder.Append(marker).Append(line);
                }
                else
                {
                    builder.Append('\n').Append(line.Length == 0 ? string.Empty : new string(' ', marker.Length) + line);
                }

                first = false;
            }
        }

        if (builder.Length > 0)
        {
            pieces.Add(new Piece(builder.ToString(), true));
        }
    }

    // Content that sits directly in the list, outside any li, becomes an item of its own.
    private static List<List<HtmlNode>> ListItems(HtmlNode list)
    {
        var items = new List<List<HtmlNode>>();
        List<HtmlNode>? loose = null;
        foreach (var child in list.Children)
        {
            if (!child.IsText && HtmlNoise.IsRemoved(child))
            {
                continue;
            }

            if (child.Tag == "li")
            {
                loose = null;
                items.Add([.. child.Children]);
            }
            else if (!child.IsText || HtmlText.Trim(child.Text).Length > 0)
            {
                if (loose is null)
                {
                    loose = [];
                    items.Add(loose);
                }

                loose.Add(child);
            }
        }

        return items;
    }

    private readonly record struct Piece(string Text, bool IsList);
}
