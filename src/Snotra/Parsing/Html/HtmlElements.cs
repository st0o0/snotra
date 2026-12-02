namespace Snotra.Parsing.Html;

internal static class HtmlElements
{
    private static readonly HashSet<string> _blockTags = new(StringComparer.Ordinal)
    {
        "address", "article", "aside", "blockquote", "body", "caption", "center", "dd", "details", "dir", "div", "dl", "dt",
        "fieldset", "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header", "hr", "html",
        "li", "main", "menu", "nav", "ol", "p", "pre", "section", "summary", "table", "tbody", "td", "tfoot", "th",
        "thead", "tr", "ul"
    };

    public static bool IsBlock(string? tag) => tag is not null && _blockTags.Contains(tag);

    public static bool IsHeading(string? tag) => tag is { Length: 2 } && tag[0] == 'h' && tag[1] is >= '1' and <= '6';
}
