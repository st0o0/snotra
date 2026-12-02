using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class PageTextTests
{
    [Fact]
    public void Clean_removes_a_leading_front_matter_block()
    {
        var page = "---\nurl: /akka/streams.md\ndescription: Streams\n---\n\n# Streams\n\nBody.\n";

        Assert.Equal("# Streams\n\nBody.", PageText.Clean(page));
    }

    [Fact]
    public void Clean_keeps_a_horizontal_rule_that_is_not_front_matter()
    {
        var page = "# Title\n\nAbove.\n\n---\n\nBelow.";

        Assert.Equal(page, PageText.Clean(page));
    }

    [Fact]
    public void Clean_turns_a_titled_container_into_a_bold_line_and_drops_the_markers()
    {
        var page = "# Streams\n\n::: warning Most violated page\nRead this first.\n:::\n\n## Rules";

        Assert.Equal("# Streams\n\n**Most violated page**\nRead this first.\n\n## Rules", PageText.Clean(page));
    }

    [Fact]
    public void Clean_drops_an_untitled_container_marker()
    {
        var page = "Intro.\n\n::: tip\nUse the built-in stage.\n:::\n";

        Assert.Equal("Intro.\n\nUse the built-in stage.", PageText.Clean(page));
    }

    [Fact]
    public void Clean_leaves_container_markers_inside_a_code_fence_alone()
    {
        var page = "```md\n::: warning Title\ntext\n:::\n```";

        Assert.Equal(page, PageText.Clean(page));
    }

    [Fact]
    public void Clean_collapses_the_blank_lines_left_behind()
    {
        var page = "A\n\n::: info\n:::\n\n\nB";

        Assert.Equal("A\n\nB", PageText.Clean(page));
    }

    [Fact]
    public void Clean_normalizes_windows_line_endings()
    {
        var page = "---\r\nurl: /a.md\r\n---\r\n\r\n# A\r\n\r\nBody.\r\n";

        Assert.Equal("# A\n\nBody.", PageText.Clean(page));
    }
}
