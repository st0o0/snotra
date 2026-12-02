using Snotra.Models;
using Snotra.Parsing;
using Snotra.Parsing.Html;

namespace Snotra.Sources.Kinds.Html;

/// <summary>What every kind that mirrors pages as HTML shares: robots.txt, the page limit, the conversion step and the refresh summary.</summary>
internal static class HtmlMirror
{
    internal const string UserAgentToken = "snotra";

    private const string AcceptHeader = "text/html,application/xhtml+xml";

    private static readonly string[] _mediaTypes = ["text/html", "application/xhtml+xml"];

    /// <summary>One page: requested as HTML and cached as the markdown the conversion makes of it.</summary>
    public static PageFetch Fetch(SourceDefinition source, string normalizedPath, string cacheFile)
    {
        var url = HtmlPagePaths.RemoteUrl(source.Url, normalizedPath);
        return new PageFetch(cacheFile, Options: new FetchOptions(url, AcceptHeader, _mediaTypes, html => HtmlToMarkdown.Convert(html, url)));
    }

    public static async Task<RobotsRules> SyncRobotsAsync(
        ConditionalFetcher fetcher,
        SourceStore store,
        SourceDefinition source,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        List<FileSync> outcomes,
        CancellationToken cancellationToken)
    {
        var options = new FetchOptions(new Uri(source.Url, "/" + RobotsTxt.FileName));
        outcomes.Add(await fetcher.SyncFileAsync(source, RobotsTxt.FileName, optional: true, known, now, cancellationToken, options: options));
        return ReadRobots(store, source);
    }

    public static RobotsRules ReadRobots(SourceStore store, SourceDefinition source) =>
        store.ReadFile(source, RobotsTxt.FileName) is { } text ? RobotsTxt.Parse(text, UserAgentToken) : RobotsRules.AllowAll;

    /// <summary>Drops what robots.txt does not allow, then cuts the rest at the limit.</summary>
    public static HtmlPagePlan Plan(Uri sourceBase, IEnumerable<string> paths, RobotsRules robots, int limit)
    {
        var allowed = new List<string>();
        var disallowed = 0;
        foreach (var path in paths.Distinct(StringComparer.Ordinal))
        {
            if (robots.IsAllowed(HtmlPagePaths.RemoteUrl(sourceBase, path).PathAndQuery))
            {
                allowed.Add(path);
            }
            else
            {
                disallowed++;
            }
        }

        var kept = allowed.Take(limit).ToList();
        return new HtmlPagePlan(kept, allowed.Count - kept.Count, disallowed, limit);
    }

    public static Task<IReadOnlyList<FileSync>> SyncPagesAsync(
        ConditionalFetcher fetcher,
        SourceDefinition source,
        HtmlPagePlan plan,
        Func<string, string?> cacheFileOf,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        int parallelism,
        CancellationToken cancellationToken)
    {
        var fetches = plan.Pages
            .Select(path => (Path: path, File: cacheFileOf(path)))
            .Where(p => p.File is not null)
            .Select(p => Fetch(source, p.Path, p.File!));
        return Mirror.SyncPagesAsync(fetcher, source, fetches, known, now, parallelism, cancellationToken);
    }

    public static SourceRefreshResult Summarize(SourceDefinition source, IReadOnlyList<FileSync> outcomes, HtmlPagePlan plan)
    {
        var notHtml = outcomes.Count(o => o.WrongMediaType);
        var summary = Mirror.Summarize(source, [.. outcomes.Where(o => !o.WrongMediaType)]);

        var notes = new List<string>();
        if (plan.LeftOut > 0)
        {
            notes.Add($"{plan.LeftOut} page(s) left out by the limit of {plan.Limit}");
        }

        if (plan.Disallowed > 0)
        {
            notes.Add($"{plan.Disallowed} page(s) skipped by robots.txt");
        }

        if (notHtml > 0)
        {
            notes.Add($"{notHtml} page(s) skipped because they are not html");
        }

        return summary with { Reason = string.Join("; ", [summary.Reason, .. notes]) };
    }
}
