using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Snotra.Parsing.Html;

/// <summary>Parses HTML, however broken, into the converter's DOM. The only place that knows the HTML library.</summary>
internal static class HtmlTree
{
    private const int MaxDepth = 256;

    public static HtmlNode Parse(string html)
    {
        var root = HtmlNode.Element("#document");
        var document = new HtmlParser().ParseDocument(html);
        if (document.DocumentElement is { } element)
        {
            root.Add(Convert(element, 0));
        }

        return root;
    }

    private static HtmlNode Convert(IElement element, int depth)
    {
        var node = HtmlNode.Element(element.LocalName.ToLowerInvariant());
        foreach (var attribute in element.Attributes)
        {
            node.SetAttribute(attribute.Name.ToLowerInvariant(), attribute.Value);
        }

        foreach (var child in element.ChildNodes)
        {
            if (child is IElement childElement)
            {
                if (depth < MaxDepth)
                {
                    node.Add(Convert(childElement, depth + 1));
                }
            }
            else if (child.NodeType == NodeType.Text)
            {
                node.Add(HtmlNode.TextNode(child.TextContent));
            }
        }

        return node;
    }
}
