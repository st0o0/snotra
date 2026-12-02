namespace Snotra.Parsing;

/// <summary>What a sitemap file lists: pages for a <c>urlset</c>, further sitemaps for a <c>sitemapindex</c>.</summary>
internal sealed record SitemapContents(IReadOnlyList<Uri> Pages, IReadOnlyList<Uri> Sitemaps)
{
    public static SitemapContents Empty { get; } = new([], []);
}
