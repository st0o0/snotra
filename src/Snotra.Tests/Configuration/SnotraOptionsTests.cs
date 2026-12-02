using Snotra.Configuration;
using Snotra.Tests.Support;

namespace Snotra.Tests.Configuration;

public sealed class SnotraOptionsTests
{
    private static SnotraOptions Bind(Dictionary<string, string?> environment, ListLogger<SnotraOptions>? logger = null)
    {
        var options = new SnotraOptions();
        SnotraOptions.BindFrom(name => environment.GetValueOrDefault(name), logger)(options);
        return options;
    }

    [Fact]
    public void Snotra_home_sets_the_cache_root()
    {
        var options = Bind(new() { [SnotraOptions.HomeVariable] = "D:/custom" });

        Assert.Equal("D:/custom", options.CacheRoot);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Without_snotra_home_the_cache_root_is_dot_snotra_in_the_user_profile(string? snotraHome)
    {
        var options = Bind(new() { [SnotraOptions.HomeVariable] = snotraHome });

        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        Assert.Equal(Path.Combine(profile, ".snotra"), options.CacheRoot);
    }

    [Fact]
    public void Freshness_and_parallelism_default_to_24_hours_and_four_pages()
    {
        var options = Bind([]);

        Assert.Equal(TimeSpan.FromHours(24), options.Freshness);
        Assert.Equal(4, options.PageParallelism);
    }

    [Fact]
    public void Freshness_and_parallelism_can_be_set_from_the_environment()
    {
        var options = Bind(new()
        {
            [SnotraOptions.FreshnessHoursVariable] = "6",
            [SnotraOptions.PageParallelismVariable] = "8"
        });

        Assert.Equal(TimeSpan.FromHours(6), options.Freshness);
        Assert.Equal(8, options.PageParallelism);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("-1")]
    public void Invalid_freshness_keeps_the_default_and_logs_a_warning(string value)
    {
        var logger = new ListLogger<SnotraOptions>();

        var options = Bind(new() { [SnotraOptions.FreshnessHoursVariable] = value }, logger);

        Assert.Equal(TimeSpan.FromHours(24), options.Freshness);
        Assert.Single(logger.Messages);
    }

    [Fact]
    public void Parallelism_below_one_keeps_the_default()
    {
        var options = Bind(new() { [SnotraOptions.PageParallelismVariable] = "0" });

        Assert.Equal(4, options.PageParallelism);
    }

    [Fact]
    public void The_html_page_limit_defaults_to_200_and_is_read_from_the_environment()
    {
        Assert.Equal(200, Bind([]).HtmlPageLimit);
        Assert.Equal(50, Bind(new() { [SnotraOptions.HtmlPageLimitVariable] = "50" }).HtmlPageLimit);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("many")]
    public void An_invalid_html_page_limit_keeps_the_default_and_warns(string value)
    {
        var logger = new ListLogger<SnotraOptions>();

        var options = Bind(new() { [SnotraOptions.HtmlPageLimitVariable] = value }, logger);

        Assert.Equal(200, options.HtmlPageLimit);
        Assert.Single(logger.Messages);
    }
}
