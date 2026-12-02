using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Sources;

public sealed class SourceKindTextTests
{
    [Theory]
    [InlineData(SourceKind.Llms, "llms")]
    [InlineData(SourceKind.Docfx, "docfx")]
    [InlineData(SourceKind.Negotiated, "negotiated")]
    [InlineData(SourceKind.Html, "html")]
    public void Every_kind_maps_to_its_text_and_back(SourceKind kind, string text)
    {
        Assert.Equal(text, SourceKindText.ToText(kind));
        Assert.True(SourceKindText.TryParse(text, out var parsed));
        Assert.Equal(kind, parsed);
    }

    [Theory]
    [InlineData("DocFX", SourceKind.Docfx)]
    [InlineData("  html ", SourceKind.Html)]
    public void TryParse_ignores_case_and_white_space(string text, SourceKind expected)
    {
        Assert.True(SourceKindText.TryParse(text, out var parsed));
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("gopher")]
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParse_rejects_text_that_names_no_kind(string? text)
    {
        Assert.False(SourceKindText.TryParse(text, out var parsed));
        Assert.Equal(SourceKind.Unknown, parsed);
    }

    [Theory]
    [InlineData(SourceKind.Unknown)]
    [InlineData((SourceKind)99)]
    public void ToText_throws_for_unknown_and_undefined_kinds(SourceKind kind)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SourceKindText.ToText(kind));
    }
}
