using Snotra.Lookup;
using Snotra.Models;
using Snotra.Tests.Support;

namespace Snotra.Tests.Lookup;

public sealed class DocumentationLibraryTests
{
    private static FakeDocSource Source() =>
        new FakeDocSource(FakeLibrary.Definition("docs"), SourceKind.Negotiated, searchable: true, hasIndex: true, [new PageEntry("Guide", "/guide.md", null, null)])
            .WithPage("/guide.md", "# Guide\n\n## Buffers\n\nUse bounded buffers.");

    [Fact]
    public void The_page_list_is_read_once_and_cached()
    {
        var source = Source();
        var library = FakeLibrary.Build(source);

        library.Pages(source);
        library.Pages(source);
        library.Search([source], SectionSearch.Terms("buffers"), 5);

        Assert.Equal(1, source.ListPagesCalls);
    }

    [Fact]
    public void Invalidate_drops_the_page_list_and_the_section_index_together()
    {
        var source = Source();
        var library = FakeLibrary.Build(source);
        library.Search([source], SectionSearch.Terms("buffers"), 5);

        library.Invalidate(source.Definition);
        library.Pages(source);

        Assert.Equal(2, source.ListPagesCalls);
    }

    [Fact]
    public void A_source_that_has_nothing_cached_is_not_cached_as_empty()
    {
        var source = new FakeDocSource(FakeLibrary.Definition("docs"), SourceKind.Negotiated, searchable: true, hasIndex: true);
        var library = FakeLibrary.Build(source);

        library.Pages(source);
        library.Pages(source);

        Assert.Equal(2, source.ListPagesCalls);
    }
}
