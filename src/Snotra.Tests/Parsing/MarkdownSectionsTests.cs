using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class MarkdownSectionsTests
{
    private const string Page = "Intro text.\n\n# Title\n\nTitle body.\n\n## First\n\nFirst body.\n\n### Deep\n\nDeep body.\n\n## Second\n\n```bash\n# not a heading\n```\n";

    [Fact]
    public void Parse_splits_at_headings_and_keeps_the_introduction()
    {
        var sections = MarkdownSections.Parse(Page);

        Assert.Equal(
            [
                (0, string.Empty, "Intro text."),
                (1, "Title", "Title body."),
                (2, "First", "First body."),
                (3, "Deep", "Deep body."),
                (2, "Second", "```bash\n# not a heading\n```"),
            ],
            sections.Select(s => (s.Level, s.Heading, s.Body)));
    }

    [Fact]
    public void Extract_returns_a_section_with_its_subsections()
    {
        var section = MarkdownSections.Extract(Page, "First");

        Assert.Equal("## First\n\nFirst body.\n\n### Deep\n\nDeep body.", section);
    }

    [Fact]
    public void Extract_ignores_case_and_leading_hashes()
    {
        var section = MarkdownSections.Extract(Page, "## deep");

        Assert.Equal("### Deep\n\nDeep body.", section);
    }

    [Fact]
    public void Extract_returns_null_for_an_unknown_heading()
    {
        Assert.Null(MarkdownSections.Extract(Page, "Missing"));
    }
}
