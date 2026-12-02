using Snotra.Parsing;

namespace Snotra.Tests.Parsing;

public sealed class RobotsTxtTests
{
    private const string Text = """
        # comment
        User-agent: *
        Disallow: /private/
        Disallow:

        User-agent: other
        User-agent: snotra
        Disallow: /secret/
        Allow: /secret/open # inline

        Sitemap: https://x.example/map.xml
        """;

    [Fact]
    public void The_group_naming_snotra_wins_over_the_star_group()
    {
        var rules = RobotsTxt.Parse(Text, "snotra");

        Assert.False(rules.IsAllowed("/secret/a"));
        Assert.True(rules.IsAllowed("/secret/open/page"));
        Assert.True(rules.IsAllowed("/private/a"));
    }

    [Fact]
    public void Other_agents_use_the_star_group_and_an_empty_disallow_allows_everything_else()
    {
        var rules = RobotsTxt.Parse(Text, "unknown");

        Assert.False(rules.IsAllowed("/private/a"));
        Assert.True(rules.IsAllowed("/secret/a"));
    }

    [Fact]
    public void Sitemap_lines_are_collected()
    {
        Assert.Equal([new Uri("https://x.example/map.xml")], RobotsTxt.Parse(Text, "snotra").Sitemaps);
    }

    [Fact]
    public void Without_rules_everything_is_allowed()
    {
        Assert.True(RobotsTxt.Parse("nonsense", "snotra").IsAllowed("/anything"));
    }
}
