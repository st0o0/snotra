namespace Snotra.Parsing.Html;

/// <summary>Finds the language label of a code block from the class names generators put on it, on its code element or on a wrapper.</summary>
internal static class CodeLanguage
{
    private const int WrapperLevels = 2;

    private static readonly string[] _prefixes = ["language-", "lang-", "highlight-source-", "mw-highlight-lang-", "highlight-"];
    private static readonly string[] _attributes = ["data-lang", "data-language"];

    public static string Of(HtmlNode pre)
    {
        var language = From(pre);
        if (language.Length > 0)
        {
            return language;
        }

        var code = pre.Children.FirstOrDefault(c => c.Tag == "code");
        if (code is not null)
        {
            language = From(code);
            if (language.Length > 0)
            {
                return language;
            }
        }

        var wrapper = pre.Parent;
        for (var level = 0; level < WrapperLevels && wrapper is not null; level++, wrapper = wrapper.Parent)
        {
            language = From(wrapper);
            if (language.Length > 0)
            {
                return language;
            }
        }

        return string.Empty;
    }

    private static string From(HtmlNode node)
    {
        foreach (var name in _attributes)
        {
            if (node.Attribute(name) is { Length: > 0 } value && value.All(char.IsLetterOrDigit))
            {
                return value;
            }
        }

        foreach (var token in node.Classes)
        {
            foreach (var prefix in _prefixes)
            {
                if (token.StartsWith(prefix, StringComparison.Ordinal) && token.Length > prefix.Length)
                {
                    return token[prefix.Length..];
                }
            }
        }

        return string.Empty;
    }
}
