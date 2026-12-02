using Microsoft.Extensions.Logging;

namespace Snotra.Configuration;

public sealed class SnotraOptions
{
    public const string HomeVariable = "SNOTRA_HOME";
    public const string FreshnessHoursVariable = "SNOTRA_FRESHNESS_HOURS";
    public const string PageParallelismVariable = "SNOTRA_PAGE_PARALLELISM";
    public const string HtmlPageLimitVariable = "SNOTRA_HTML_PAGE_LIMIT";

    public string CacheRoot { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".snotra");

    public int FreshnessHours { get; set; } = 24;

    public int PageParallelism { get; set; } = 4;

    /// <summary>The most pages a source mirrors when it converts HTML; a larger site is cut at this number.</summary>
    public int HtmlPageLimit { get; set; } = 200;

    public TimeSpan Freshness => TimeSpan.FromHours(FreshnessHours);

    public static Action<SnotraOptions> BindFromEnvironment(ILogger? logger = null) =>
        BindFrom(Environment.GetEnvironmentVariable, logger);

    internal static Action<SnotraOptions> BindFrom(Func<string, string?> environment, ILogger? logger = null)
    {
        return options =>
        {
            var home = environment(HomeVariable);
            if (!string.IsNullOrWhiteSpace(home))
            {
                options.CacheRoot = home;
            }

            var freshness = environment(FreshnessHoursVariable);
            if (!string.IsNullOrEmpty(freshness))
            {
                if (int.TryParse(freshness, out var hours) && hours >= 0)
                {
                    options.FreshnessHours = hours;
                }
                else
                {
                    logger?.LogWarning("Invalid {Variable} value '{Value}', using default {Default}h", FreshnessHoursVariable, freshness, options.FreshnessHours);
                }
            }

            var parallelism = environment(PageParallelismVariable);
            if (!string.IsNullOrEmpty(parallelism))
            {
                if (int.TryParse(parallelism, out var pages) && pages >= 1)
                {
                    options.PageParallelism = pages;
                }
                else
                {
                    logger?.LogWarning("Invalid {Variable} value '{Value}', using default {Default}", PageParallelismVariable, parallelism, options.PageParallelism);
                }
            }

            var limit = environment(HtmlPageLimitVariable);
            if (!string.IsNullOrEmpty(limit))
            {
                if (int.TryParse(limit, out var count) && count >= 1)
                {
                    options.HtmlPageLimit = count;
                }
                else
                {
                    logger?.LogWarning("Invalid {Variable} value '{Value}', using default {Default}", HtmlPageLimitVariable, limit, options.HtmlPageLimit);
                }
            }
        };
    }
}
