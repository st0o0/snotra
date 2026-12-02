namespace Snotra.Parsing;

/// <summary>
/// The rules of a robots.txt that apply to snotra, with simple prefix matching. The longest matching rule wins and an
/// allow wins a tie. Wildcards are not interpreted, so a rule containing <c>*</c> only matches that literal prefix.
/// </summary>
internal sealed class RobotsRules
{
    private readonly IReadOnlyList<(string Prefix, bool Allow)> _rules;

    public RobotsRules(IReadOnlyList<(string Prefix, bool Allow)> rules, IReadOnlyList<Uri> sitemaps)
    {
        _rules = rules;
        Sitemaps = sitemaps;
    }

    public static RobotsRules AllowAll { get; } = new([], []);

    /// <summary>The <c>Sitemap:</c> lines, which apply whatever the user agent.</summary>
    public IReadOnlyList<Uri> Sitemaps { get; }

    public bool IsAllowed(string pathAndQuery)
    {
        var best = -1;
        var allowed = true;
        foreach (var (prefix, allow) in _rules)
        {
            if (prefix.Length == 0 || !pathAndQuery.StartsWith(prefix, StringComparison.Ordinal))
            {
                continue;
            }

            if (prefix.Length > best || (prefix.Length == best && allow))
            {
                best = prefix.Length;
                allowed = allow;
            }
        }

        return allowed;
    }
}
