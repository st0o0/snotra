using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class DocfxMarkdownTests
{
    [Theory]
    [InlineData("> [!NOTE]\n> Careful.", "> **Note**\n> Careful.")]
    [InlineData("> [!WARNING]\n> Careful.", "> **Warning**\n> Careful.")]
    [InlineData("> [!TIP] Short one", "> **Tip** Short one")]
    [InlineData("> [!IMPORTANT]", "> **Important**")]
    public void Alerts_become_bold_label_lines(string input, string expected) =>
        Assert.Equal(expected, DocfxMarkdown.Convert(input));

    [Fact]
    public void Code_includes_become_a_one_line_reference_to_the_file()
    {
        Assert.Equal("Code sample (csharp): src/A.cs#L1-L5", DocfxMarkdown.Convert("""[!code-csharp[Main](src/A.cs#L1-L5 "title")]"""));
        Assert.Equal("Code sample: src/A.cs", DocfxMarkdown.Convert("[!code[](src/A.cs)]"));
    }

    [Fact]
    public void File_includes_become_a_reference()
    {
        Assert.Equal("Included file: shared/note.md", DocfxMarkdown.Convert("[!INCLUDE [note](shared/note.md)]"));
    }

    [Fact]
    public void Cross_references_become_the_text_of_the_uid()
    {
        Assert.Equal("See Akka.Actor.IActorRef now", DocfxMarkdown.Convert("See <xref:Akka.Actor.IActorRef> now"));
        Assert.Equal("See List`1", DocfxMarkdown.Convert("See <xref:List%601?displayProperty=nameWithType>"));
        Assert.Equal("read Actor Systems here", DocfxMarkdown.Convert("read [Actor Systems](xref:actor-systems) here"));
        Assert.Equal("read actor-systems here", DocfxMarkdown.Convert("read [](xref:actor-systems) here"));
        Assert.Equal("read Streams", DocfxMarkdown.Convert("read [Streams](xref:streams-integration#part)"));
    }

    [Fact]
    public void Fenced_and_inline_code_are_left_alone()
    {
        var fenced = "```\n> [!NOTE]\n<xref:a.b>\n```";

        Assert.Equal(fenced, DocfxMarkdown.Convert(fenced));
        Assert.Equal("Write `[!code-csharp[a](b)]` literally", DocfxMarkdown.Convert("Write `[!code-csharp[a](b)]` literally"));
    }

    [Fact]
    public void Plain_markdown_is_unchanged()
    {
        var text = "# Title\n\n- [link](https://example.com)\n\n> quote";

        Assert.Equal(text, DocfxMarkdown.Convert(text));
    }
}
