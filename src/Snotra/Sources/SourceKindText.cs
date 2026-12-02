using Snotra.Models;

namespace Snotra.Sources;

/// <summary>The one mapping between <see cref="SourceKind"/> and its lower-case text in <c>.snotra.json</c> and <c>meta.json</c>.</summary>
public static class SourceKindText
{
    /// <summary>Reads the text of a kind, ignoring case and surrounding white space. False for text that names no kind.</summary>
    public static bool TryParse(string? text, out SourceKind kind)
    {
        kind = text?.Trim().ToLowerInvariant() switch
        {
            "llms" => SourceKind.Llms,
            "docfx" => SourceKind.Docfx,
            "negotiated" => SourceKind.Negotiated,
            "html" => SourceKind.Html,
            _ => SourceKind.Unknown
        };

        return kind != SourceKind.Unknown;
    }

    public static string ToText(SourceKind kind) => kind switch
    {
        SourceKind.Llms => "llms",
        SourceKind.Docfx => "docfx",
        SourceKind.Negotiated => "negotiated",
        SourceKind.Html => "html",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "the kind has no text form")
    };
}
