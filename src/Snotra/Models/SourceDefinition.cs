namespace Snotra.Models;

public sealed record SourceDefinition(
    string Name,
    Uri Url,
    SourceKind? Kind = null,
    Uri? Markdown = null,
    Uri? Index = null,
    IReadOnlyList<string>? Pages = null,
    string? Description = null);
