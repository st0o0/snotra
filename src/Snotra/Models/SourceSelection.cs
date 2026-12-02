using Snotra.Sources;

namespace Snotra.Models;

public sealed record SourceSelection(IReadOnlyList<IDocSource> Sources, string? Error);
