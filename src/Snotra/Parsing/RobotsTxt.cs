namespace Snotra.Parsing;

/// <summary>Reads a robots.txt for one user agent: the group naming the agent, else the group for <c>*</c>.</summary>
internal static class RobotsTxt
{
    public const string FileName = "robots.txt";

    public static RobotsRules Parse(string text, string agent)
    {
        var groups = new List<(List<string> Agents, List<(string Prefix, bool Allow)> Rules)>();
        var sitemaps = new List<Uri>();
        var inAgentLines = false;

        foreach (var raw in text.ReplaceLineEndings("\n").Split('\n'))
        {
            var line = raw;
            var comment = line.IndexOf('#', StringComparison.Ordinal);
            if (comment >= 0)
            {
                line = line[..comment];
            }

            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon < 0)
            {
                continue;
            }

            var field = line[..colon].Trim().ToLowerInvariant();
            var value = line[(colon + 1)..].Trim();
            switch (field)
            {
                case "user-agent":
                    if (!inAgentLines)
                    {
                        groups.Add(([], []));
                    }

                    groups[^1].Agents.Add(value.ToLowerInvariant());
                    inAgentLines = true;
                    break;
                case "allow" or "disallow":
                    inAgentLines = false;
                    if (groups.Count > 0)
                    {
                        groups[^1].Rules.Add((value, field == "allow"));
                    }

                    break;
                case "sitemap":
                    if (Uri.TryCreate(value, UriKind.Absolute, out var sitemap) && sitemap.Scheme is "http" or "https")
                    {
                        sitemaps.Add(sitemap);
                    }

                    break;
                default:
                    inAgentLines = false;
                    break;
            }
        }

        var wanted = agent.ToLowerInvariant();
        var named = groups.Where(g => g.Agents.Contains(wanted)).SelectMany(g => g.Rules);
        var anonymous = groups.Where(g => g.Agents.Contains("*")).SelectMany(g => g.Rules);
        var chosen = groups.Exists(g => g.Agents.Contains(wanted)) ? named : anonymous;
        return new RobotsRules([.. chosen], sitemaps);
    }
}
