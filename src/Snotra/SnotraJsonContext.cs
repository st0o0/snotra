using System.Text.Json.Serialization;
using Snotra.Models;

namespace Snotra;

[JsonSerializable(typeof(SnotraProjectFile))]
[JsonSerializable(typeof(SourceMetadata))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = System.Text.Json.JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
internal sealed partial class SnotraJsonContext : JsonSerializerContext;
