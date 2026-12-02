using Snotra.Sources;

namespace Snotra.Models;

/// <summary>Where a requested page lives: the source and the path inside it, or the reason it could not be placed.</summary>
public sealed record PageLocation(IDocSource? Source, string Path, string? Error);
