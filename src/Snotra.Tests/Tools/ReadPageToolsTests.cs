using Snotra.Tests.Support;
using Snotra.Tools;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Tools;

public sealed class ReadPageToolsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ReadPageTools CreateRichTools() => new(
        new CachedLibrary().WithFixture("rich", CachedLibrary.Rich).Build());

    [Fact]
    public async Task Whole_page() => await Verify(await CreateRichTools().ReadPage("rich", "/csharp/coding-standards.md", cancellationToken: Ct));

    [Fact]
    public async Task One_section_of_a_page()
    {
        var tools = new ReadPageTools(new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/guide.md", "# Guide\n\nIntro.\n\n## Setup\n\nInstall it.\n\n### Details\n\nMore.\n\n## Usage\n\nRun it.", "Guide")
            .Build());

        await Verify(await tools.ReadPage("rich", "/guide.md", "Setup", Ct));
    }

    [Fact]
    public async Task Page_not_found_lists_the_closest_paths() => await Verify(await CreateRichTools().ReadPage("rich", "/csharp/type-desing.md", cancellationToken: Ct));

    [Fact]
    public async Task An_unknown_heading_lists_the_headings_of_the_page()
    {
        var tools = new ReadPageTools(new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/guide.md", "# Guide\n\n## Setup\n\nx\n\n## Usage\n\ny", "Guide")
            .Build());

        Assert.Equal(
            "No section 'Nope' on /guide.md. Headings on this page: Guide, Setup, Usage.",
            await tools.ReadPage("rich", "/guide.md", "Nope", Ct));
    }

    [Fact]
    public async Task A_large_section_is_returned_without_its_subsections_and_lists_them()
    {
        var keep = new string('k', 3000);
        var oldest = new string('o', 3000);
        var tools = new ReadPageTools(new CachedLibrary()
            .AddPage(CachedLibrary.Rich, "/sbr.md", $"# SBR\n\n## Picking a Strategy\n\nOverview.\n\n### Keep `Majority`\n\n{keep}\n\n### Keep Oldest\n\n{oldest}", "SBR")
            .Build());

        Assert.Equal(
            "## Picking a Strategy\n\nOverview.\n\nSub-sections of 'Picking a Strategy' not included (pass a name as heading to read it):\n- Keep Majority (3021 chars)\n- Keep Oldest (3017 chars)",
            await tools.ReadPage("rich", "/sbr.md", "Picking a Strategy", Ct));
    }

    private static ReadPageTools CreatePersistenceTools() => new(new CachedLibrary()
        .AddPage(CachedLibrary.Rich, "/p.md", "# Persistence\n\n## Recovery\n\nR.\n\n## Internal Stash\n\nS.\n\n## Failures\n\nF.", "Persistence")
        .Build());

    [Fact]
    public async Task Several_headings_return_the_sections_in_page_order()
    {
        Assert.Equal(
            "## Recovery\n\nR.\n\n## Failures\n\nF.",
            await CreatePersistenceTools().ReadPage("rich", "/p.md", "Failures; Recovery", Ct));
    }

    [Fact]
    public async Task A_missing_heading_among_several_is_named_after_the_found_sections()
    {
        Assert.Equal(
            "## Recovery\n\nR.\n\nNot found: 'Snapshots'. Headings on this page: Persistence, Recovery, Internal Stash, Failures.",
            await CreatePersistenceTools().ReadPage("rich", "/p.md", "Recovery; Snapshots", Ct));
    }

    [Fact]
    public async Task No_heading_found_among_several_keeps_the_no_section_message()
    {
        Assert.Equal(
            "No section 'Nope; Missing' on /p.md. Headings on this page: Persistence, Recovery, Internal Stash, Failures.",
            await CreatePersistenceTools().ReadPage("rich", "/p.md", "Nope; Missing", Ct));
    }

    [Fact]
    public async Task An_unknown_source_names_the_loaded_sources()
    {
        Assert.Equal("Unknown source 'x'. Loaded sources: rich.", await CreateRichTools().ReadPage("x", "/a.md", cancellationToken: Ct));
    }

    [Fact]
    public async Task A_source_that_is_not_cached_says_so()
    {
        var tools = new ReadPageTools(new CachedLibrary().WithSource(CachedLibrary.Rich).Build());

        Assert.Equal(
            "Source 'rich' is not cached yet. Run `snotra refresh` or wait for the server to fetch it.",
            await tools.ReadPage("rich", "/a.md", cancellationToken: Ct));
    }

    [Fact]
    public async Task An_oversized_page_is_cut_at_a_line_break_with_a_notice()
    {
        var page = "# Big\n\n" + string.Join('\n', Enumerable.Range(0, 10_000).Select(i => $"Line {i}: content"));
        var tools = new ReadPageTools(new CachedLibrary().AddPage(CachedLibrary.Rich, "/big.md", page, "Big").Build());

        var result = await tools.ReadPage("rich", "/big.md", cancellationToken: Ct);

        var notice = result.IndexOf("\n\n[Output truncated", StringComparison.Ordinal);
        Assert.True(notice > 0);
        Assert.StartsWith("Line ", result.AsSpan()[(result.LastIndexOf('\n', notice - 1) + 1)..notice]);
        Assert.EndsWith("narrow the query.]", result);
    }
}
