namespace Snotra.Tests.Eval;

public sealed class EvalFixtureTests
{
    [Fact]
    public void The_fixture_provides_the_searchable_sources_anvil_and_terp()
    {
        var fixture = EvalFixture.Load();

        Assert.Equal(["anvil", "terp"], fixture.Library.Sources.Select(s => s.Definition.Name));
        Assert.All(fixture.Library.Sources, s => Assert.True(s.IsSearchable));
    }

    [Fact]
    public void The_docfx_fixture_provides_the_seven_akka_pages_apart_from_anvil_and_terp()
    {
        var fixture = EvalFixture.LoadDocfx();
        var source = Assert.Single(fixture.Library.Sources);

        var pages = fixture.Library.Pages(source);

        Assert.Equal("akka", source.Definition.Name);
        Assert.NotNull(pages);
        Assert.Equal(7, pages.Count);
        Assert.Equal([], pages.Where(p => source.ReadCachedPage(p.Path) is null).Select(p => p.Path));
    }

    [Theory]
    [InlineData("anvil", 33)]
    [InlineData("terp", 63)]
    public void Every_page_in_the_index_of_a_source_is_present(string name, int expectedPages)
    {
        var fixture = EvalFixture.Load();
        var source = fixture.Library.Find(name);
        Assert.NotNull(source);

        var pages = fixture.Library.Pages(source);

        Assert.NotNull(pages);
        Assert.Equal(expectedPages, pages.Count);
        Assert.Equal([], pages.Where(p => source.ReadCachedPage(p.Path) is null).Select(p => p.Path));
    }
}
