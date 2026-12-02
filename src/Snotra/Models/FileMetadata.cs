using System.Text.Json.Serialization;

namespace Snotra.Models;

public sealed record FileMetadata(
    [property: JsonPropertyName("etag")] string? ETag,
    DateTimeOffset FetchedAt,
    bool NotFound = false);
