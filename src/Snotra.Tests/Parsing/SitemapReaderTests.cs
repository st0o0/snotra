using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class SitemapReaderTests
{
    [Fact]
    public void A_urlset_lists_its_pages()
    {
        var contents = SitemapReader.Parse("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><url><loc> https://x.example/a </loc><lastmod>1</lastmod></url><url><loc>https://x.example/b</loc></url></urlset>""");

        Assert.Equal(["https://x.example/a", "https://x.example/b"], contents.Pages.Select(u => u.AbsoluteUri));
        Assert.Empty(contents.Sitemaps);
    }

    [Fact]
    public void A_sitemap_index_lists_its_sitemaps()
    {
        var contents = SitemapReader.Parse("""<sitemapindex><sitemap><loc>https://x.example/s1.xml</loc></sitemap></sitemapindex>""");

        Assert.Empty(contents.Pages);
        Assert.Equal("https://x.example/s1.xml", Assert.Single(contents.Sitemaps).AbsoluteUri);
    }

    [Theory]
    [InlineData("<html>not xml")]
    [InlineData("")]
    [InlineData("""<!DOCTYPE x [<!ENTITY a "b">]><urlset/>""")]
    public void Anything_else_reads_as_empty(string text)
    {
        var contents = SitemapReader.Parse(text);

        Assert.Empty(contents.Pages);
        Assert.Empty(contents.Sitemaps);
    }
}
