using Snotra.Models;
using Snotra.Parsing;
using Snotra.Tests.Support;

namespace Snotra.Tests.Parsing;

public sealed class LlmsPageIndexTests
{
    [Fact]
    public void Parse_reads_title_path_description_and_section()
    {
        var pages = LlmsPageIndex.Parse(SiteFixtures.ReadText("rich", "llms.txt"));

        Assert.Equal(
            [
                new PageEntry("Coding Standards", "/csharp/coding-standards.md", "Formatting and naming rules", "C#"),
                new PageEntry("Type Design", "/csharp/type-design.md", "Records and sealed types", "C#"),
                new PageEntry("Streams", "/akka/streams.md", "Akka.Streams conventions", "Akka"),
                new PageEntry("Terp Usage", "/terp/usage.md", "Using the Terp foundation library", "Terp"),
            ],
            pages);
    }

    [Fact]
    public void Parse_ignores_external_links()
    {
        var pages = LlmsPageIndex.Parse(SiteFixtures.ReadText("rich", "llms.txt"));

        Assert.DoesNotContain(pages, p => p.Title == "Elsewhere");
    }

    [Fact]
    public void Parse_handles_links_without_description_or_section()
    {
        var pages = LlmsPageIndex.Parse(SiteFixtures.ReadText("plain", "llms.txt"));

        Assert.Equal(
            [
                new PageEntry("Getting Started", "/guide/getting-started.md", "First steps", null),
                new PageEntry("Configuration", "/guide/configuration.md", "Settings", null),
            ],
            pages);
    }

    [Fact]
    public void Parse_accepts_a_link_with_no_description()
    {
        var pages = LlmsPageIndex.Parse("## Docs\n- [Only](/only.md)\n");

        Assert.Equal([new PageEntry("Only", "/only.md", null, "Docs")], pages);
    }

    [Fact]
    public void Parse_lists_a_page_once()
    {
        var pages = LlmsPageIndex.Parse("- [A](/a.md)\n- [A again](/a.md)\n");

        Assert.Equal([new PageEntry("A", "/a.md", null, null)], pages);
    }

    [Fact]
    public void MirrorPaths_include_links_outside_list_items_and_skip_external_ones()
    {
        const string index = "# Site\n\nStart with [Intro](/intro.md) or read on.\n\n- [Listed](/listed.md): In a bullet\n- [Again](/listed.md#part)\n\n| Page |\n|---|\n| [Table](/table.md?x=1) |\n\n[Other](https://elsewhere.example/o.md)";

        Assert.Equal(["/intro.md", "/listed.md", "/table.md"], LlmsPageIndex.MirrorPaths(index));
    }

    [Fact]
    public void MirrorPaths_of_the_rich_fixture_are_its_site_relative_pages()
    {
        var paths = LlmsPageIndex.MirrorPaths(SiteFixtures.ReadText("rich", "llms.txt"));

        Assert.Equal(["/csharp/coding-standards.md", "/csharp/type-design.md", "/akka/streams.md", "/terp/usage.md"], paths);
    }
}
