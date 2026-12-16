using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class DocfxCodeIncludesTests
{
    private const string Source =
        "namespace Docs\n{\n    public class Sample\n    {\n        #region Greeting\n        public string Greet()\n        {\n            #region Inner\n            return \"hi\";\n            #endregion\n        }\n        #endregion\n\n        // <Tagged>\n        public int Two() => 2;\n        // </Tagged>\n    }\n}";

    [Fact]
    public void Files_lists_each_included_file_once_without_region_or_lines_and_skips_fenced_code()
    {
        var page = "Intro.\n\n[!code-csharp[Main](../src/A.cs?name=one)]\n\n[!code-csharp[Main](../src/A.cs?name=two \"title\")]\n\n[!code[](conf/b.conf#L1-L3)]\n\n```\n[!code[](in/fence.cs)]\n```";

        Assert.Equal(["../src/A.cs", "conf/b.conf"], DocfxCodeIncludes.Files(page));
    }

    [Fact]
    public void Snippet_returns_a_named_region_without_indentation_and_without_region_lines()
    {
        Assert.Equal(
            "public string Greet()\n{\n    return \"hi\";\n}",
            DocfxCodeIncludes.Snippet(Source, "../src/A.cs?name=Greeting"));
    }

    [Fact]
    public void Snippet_finds_a_region_marked_by_comment_tags_and_ignores_the_case_of_the_name()
    {
        Assert.Equal("public int Two() => 2;", DocfxCodeIncludes.Snippet(Source, "A.cs?name=tagged"));
    }

    [Theory]
    [InlineData("A.cs#L3-L4", "public class Sample\n{")]
    [InlineData("A.cs#L1", "namespace Docs")]
    [InlineData("A.cs?start=1&end=2", "namespace Docs\n{")]
    public void Snippet_returns_the_named_lines(string reference, string expected) =>
        Assert.Equal(expected, DocfxCodeIncludes.Snippet(Source, reference));

    [Fact]
    public void Snippet_returns_the_whole_file_when_nothing_is_selected()
    {
        Assert.Equal("a = 1\nb = 2", DocfxCodeIncludes.Snippet("a = 1\r\nb = 2\r\n", "conf/b.conf"));
    }

    [Theory]
    [InlineData("A.cs?name=Missing")]
    [InlineData("A.cs#L900")]
    [InlineData("A.cs?highlight=2")]
    public void Snippet_is_null_when_the_reference_selects_nothing(string reference) =>
        Assert.Null(DocfxCodeIncludes.Snippet(Source, reference));

    [Theory]
    [InlineData("csharp", "A.cs", "csharp")]
    [InlineData(null, "A.cs", "csharp")]
    [InlineData(null, "Reference.conf", "hocon")]
    [InlineData(null, "notes.txt", "")]
    public void Language_is_the_named_one_or_the_one_of_the_extension(string? named, string file, string expected) =>
        Assert.Equal(expected, DocfxCodeIncludes.Language(named, file));
}
