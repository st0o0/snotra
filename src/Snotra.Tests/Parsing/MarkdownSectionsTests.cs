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

    [Fact]
    public void Extract_finds_a_heading_written_without_its_code_marks()
    {
        var page = "# Doc\n\n## Automatic `ActorSystem` and Process Termination\n\nBody.";

        Assert.Equal(
            "## Automatic `ActorSystem` and Process Termination\n\nBody.",
            MarkdownSections.Extract(page, "Automatic ActorSystem and Process Termination"));
    }

    [Fact]
    public void Extract_ignores_emphasis_marks_and_whitespace_runs()
    {
        var page = "# Doc\n\n## **Bold**  and _soft_ ~~gone~~\n\nBody.";

        Assert.Equal("## **Bold**  and _soft_ ~~gone~~\n\nBody.", MarkdownSections.Extract(page, "bold and   SOFT gone"));
    }

    [Fact]
    public void Extract_finds_a_heading_with_a_link_by_its_link_text()
    {
        var page = "# Doc\n\n## Using [Terp](https://terp.example) hosting\n\nBody.";

        Assert.Equal("## Using [Terp](https://terp.example) hosting\n\nBody.", MarkdownSections.Extract(page, "using terp hosting"));
    }

    [Fact]
    public void Extract_treats_an_underscore_inside_an_identifier_like_any_other_mark()
    {
        var page = "# Doc\n\n## The `snake_case_name` option\n\nBody.";

        Assert.Equal("## The `snake_case_name` option\n\nBody.", MarkdownSections.Extract(page, "The snake_case_name option"));
        Assert.Equal("## The `snake_case_name` option\n\nBody.", MarkdownSections.Extract(page, "The snakecasename option"));
    }

    [Fact]
    public void Extract_returns_the_one_heading_that_contains_the_text()
    {
        var page = "# Doc\n\n## Setup\n\nA.\n\n## Running the shutdown sequence\n\nB.";

        Assert.Equal("## Running the shutdown sequence\n\nB.", MarkdownSections.Extract(page, "shutdown sequence"));
    }

    [Fact]
    public void Extract_returns_null_when_several_headings_contain_the_text()
    {
        var page = "# Doc\n\n## Shutdown hooks\n\nA.\n\n## Shutdown phases\n\nB.";

        Assert.Null(MarkdownSections.Extract(page, "Shutdown"));
    }

    [Fact]
    public void Extract_prefers_the_exact_heading_over_a_containing_one()
    {
        var page = "# Doc\n\n## Recovery customization\n\nA.\n\n## Recovery\n\nB.";

        Assert.Equal("## Recovery\n\nB.", MarkdownSections.Extract(page, "Recovery"));
    }

    private const string Persistence = "# Doc\n\n## Recovery\n\nR.\n\n### Recovery status\n\nRS.\n\n## Internal Stash\n\nS.\n\n## Failures\n\nF.\n\n## Stop; then restart\n\nX.";

    [Fact]
    public void ExtractMany_returns_the_sections_in_page_order()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Failures; Recovery");

        Assert.Equal("## Recovery\n\nR.\n\n### Recovery status\n\nRS.\n\n## Failures\n\nF.", result.Text);
        Assert.Empty(result.NotFound);
    }

    [Fact]
    public void ExtractMany_does_not_repeat_a_section_inside_another_requested_section()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Recovery; Recovery status");

        Assert.Equal("## Recovery\n\nR.\n\n### Recovery status\n\nRS.", result.Text);
        Assert.Empty(result.NotFound);
    }

    [Fact]
    public void ExtractMany_returns_a_section_once_when_it_is_named_twice()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Failures; failures");

        Assert.Equal("## Failures\n\nF.", result.Text);
        Assert.Empty(result.NotFound);
    }

    [Fact]
    public void ExtractMany_names_the_headings_that_were_not_found()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Failures; Snapshots; Nope");

        Assert.Equal("## Failures\n\nF.", result.Text);
        Assert.Equal(["Snapshots", "Nope"], result.NotFound);
    }

    [Fact]
    public void ExtractMany_tries_the_whole_argument_as_one_heading_first()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Stop; then restart");

        Assert.Equal("## Stop; then restart\n\nX.", result.Text);
        Assert.Empty(result.NotFound);
    }

    [Fact]
    public void ExtractMany_finds_nothing_for_unknown_headings()
    {
        var result = MarkdownSections.ExtractMany(Persistence, "Nope; Missing");

        Assert.Null(result.Text);
        Assert.Equal(["Nope", "Missing"], result.NotFound);
    }
}
