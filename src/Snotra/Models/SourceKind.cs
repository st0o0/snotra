using System.Text.Json.Serialization;
using Snotra.Sources;

namespace Snotra.Models;

/// <summary>
/// The protocol a documentation site is served by. The lower-case text of each member is the form used in
/// <c>.snotra.json</c> and <c>meta.json</c>; <see cref="SourceKindText"/> is the only place that maps it.
/// </summary>
[JsonConverter(typeof(SourceKindJsonConverter))]
public enum SourceKind
{
    Unknown = 0,
    Llms = 1,
    Docfx = 2,
    Negotiated = 3,
    Html = 4
}
