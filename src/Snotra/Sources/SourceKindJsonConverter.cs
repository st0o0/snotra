using System.Text.Json;
using System.Text.Json.Serialization;
using Snotra.Models;

namespace Snotra.Sources;

/// <summary>
/// Reads and writes a kind as its lower-case text in <c>meta.json</c>. Text this build does not know reads as
/// <see cref="SourceKind.Unknown"/>, which the factory serves like a cache from before kinds.
/// </summary>
internal sealed class SourceKindJsonConverter : JsonConverter<SourceKind>
{
    public override SourceKind Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        SourceKindText.TryParse(reader.GetString(), out var kind);
        return kind;
    }

    public override void Write(Utf8JsonWriter writer, SourceKind value, JsonSerializerOptions options) =>
        writer.WriteStringValue(SourceKindText.ToText(value));
}
