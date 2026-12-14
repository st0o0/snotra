namespace Snotra.Models;

public sealed record SnotraProjectSource(
    string? Name,
    string? Url,
    string? Kind = null,
    string? Markdown = null,
    string? Index = null,
    IReadOnlyList<string>? Pages = null,
    string? Description = null);
