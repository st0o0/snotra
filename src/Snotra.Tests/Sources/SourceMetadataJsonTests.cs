using System.Text.Json;
using Snotra.Models;

namespace Snotra.Tests.Sources;

public sealed class SourceMetadataJsonTests
{
    [Theory]
    [InlineData("llms", SourceKind.Llms)]
    [InlineData("docfx", SourceKind.Docfx)]
    [InlineData("negotiated", SourceKind.Negotiated)]
    [InlineData("html", SourceKind.Html)]
    public void Reads_the_meta_json_written_by_earlier_builds(string text, SourceKind expected)
    {
        var json = $$$"""{"files":{"llms.txt":{"etag":"\"a\"","fetchedAt":"2026-12-02T08:30:00+00:00"}},"kind":"{{{text}}}"}""";

        var metadata = JsonSerializer.Deserialize(json, SnotraJsonContext.Default.SourceMetadata);

        Assert.Equal(expected, metadata!.Kind);
        Assert.Equal(new DateTimeOffset(2026, 12, 2, 8, 30, 0, TimeSpan.Zero), metadata.Files!["llms.txt"].FetchedAt);
    }

    [Fact]
    public void Reads_a_meta_json_without_a_kind_as_not_probed()
    {
        var metadata = JsonSerializer.Deserialize("""{"files":{}}""", SnotraJsonContext.Default.SourceMetadata);

        Assert.Null(metadata!.Kind);
    }

    [Fact]
    public void Reads_a_stale_kind_text_as_unknown()
    {
        var metadata = JsonSerializer.Deserialize("""{"kind":"gopher"}""", SnotraJsonContext.Default.SourceMetadata);

        Assert.Equal(SourceKind.Unknown, metadata!.Kind);
    }

    [Theory]
    [InlineData(SourceKind.Llms, "llms")]
    [InlineData(SourceKind.Docfx, "docfx")]
    [InlineData(SourceKind.Negotiated, "negotiated")]
    [InlineData(SourceKind.Html, "html")]
    public void Writes_the_kind_as_lower_case_text(SourceKind kind, string text)
    {
        var json = JsonSerializer.Serialize(new SourceMetadata(null, kind), SnotraJsonContext.Default.SourceMetadata);

        Assert.Equal($$$"""{"kind":"{{{text}}}"}""", json);
    }
}
