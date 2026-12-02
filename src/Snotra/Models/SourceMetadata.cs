namespace Snotra.Models;

public sealed record SourceMetadata(IReadOnlyDictionary<string, FileMetadata>? Files, SourceKind? Kind = null);
