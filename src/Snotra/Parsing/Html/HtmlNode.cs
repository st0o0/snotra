namespace Snotra.Parsing.Html;

/// <summary>
/// The small DOM the converter walks: elements with lower-case names and attributes, and text nodes.
/// Keeping it separate from the parser means the conversion does not depend on any HTML library.
/// </summary>
internal sealed class HtmlNode
{
    private static readonly char[] _classSeparators = [' ', '\t', '\n', '\r', '\f'];

    private readonly List<HtmlNode> _children = [];
    private Dictionary<string, string>? _attributes;
    private string[]? _classes;

    private HtmlNode(string? tag, string text)
    {
        Tag = tag;
        Text = text;
    }

    /// <summary>Lower-case element name; null for a text node.</summary>
    public string? Tag { get; }

    /// <summary>The characters of a text node; empty for an element.</summary>
    public string Text { get; }

    public HtmlNode? Parent { get; private set; }

    public IReadOnlyList<HtmlNode> Children => _children;

    public bool IsText => Tag is null;

    public IReadOnlyList<string> Classes => _classes ??= (Attribute("class") ?? string.Empty).Split(_classSeparators, StringSplitOptions.RemoveEmptyEntries);

    public static HtmlNode Element(string tag) => new(tag, string.Empty);

    public static HtmlNode TextNode(string text) => new(null, text);

    public void Add(HtmlNode child)
    {
        child.Parent = this;
        _children.Add(child);
    }

    public void SetAttribute(string name, string value)
    {
        _attributes ??= new Dictionary<string, string>(StringComparer.Ordinal);
        _attributes[name] = value;
        if (name == "class")
        {
            _classes = null;
        }
    }

    public string? Attribute(string name) => _attributes is not null && _attributes.TryGetValue(name, out var value) ? value : null;

    public bool Has(string name) => _attributes is not null && _attributes.ContainsKey(name);

    public bool HasClass(string name) => Classes.Any(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
}
