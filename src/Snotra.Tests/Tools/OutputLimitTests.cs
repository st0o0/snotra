using Snotra.Tools;

namespace Snotra.Tests.Tools;

public sealed class OutputLimitTests
{
    [Fact]
    public void Short_output_passes_through_unchanged()
    {
        Assert.Equal("Hello", OutputLimit.Truncate("Hello"));
    }

    [Fact]
    public void Line_endings_become_line_feeds()
    {
        Assert.Equal("a\nb\nc\nd", OutputLimit.Truncate("a\r\nb\rc\nd"));
    }

    [Fact]
    public void Long_output_is_cut_at_a_line_break_and_ends_with_the_notice()
    {
        var input = string.Join('\n', Enumerable.Range(0, 10_000).Select(i => $"Line {i}: content"));

        var result = OutputLimit.Truncate(input);

        var notice = result.IndexOf("\n\n[Output truncated", StringComparison.Ordinal);
        Assert.True(notice > 0);
        Assert.True(notice <= OutputLimit.MaxLength);
        Assert.StartsWith("Line ", result.AsSpan()[(result.LastIndexOf('\n', notice - 1) + 1)..notice]);
        Assert.EndsWith("narrow the query.]", result);
    }

    [Fact]
    public void Output_without_line_breaks_is_cut_at_the_limit()
    {
        var result = OutputLimit.Truncate(new string('x', OutputLimit.MaxLength + 10));

        Assert.StartsWith(new string('x', OutputLimit.MaxLength) + "\n\n[Output truncated", result);
    }
}
