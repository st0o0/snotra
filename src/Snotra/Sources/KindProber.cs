using System.Text.Json;
using Snotra.Models;

namespace Snotra.Sources;

/// <summary>
/// Decides the kind of a site that does not name one. The llms.txt step is not here: it is the refresh of the
/// llms kind itself, so a site with llms.txt costs no extra request. This runs the remaining steps in order:
/// toc.json, markdown content negotiation on the base URL, sitemap.xml.
/// </summary>
public sealed class KindProber
{
    private const string MarkdownMediaType = "text/markdown";

    private readonly ConditionalFetcher _fetcher;

    public KindProber(ConditionalFetcher fetcher)
    {
        _fetcher = fetcher;
    }

    internal async Task<KindProbeResult> ProbeAsync(SourceDefinition source, CancellationToken cancellationToken)
    {
        var attempts = new List<string>();

        var toc = await _fetcher.ProbeAsync(ConditionalFetcher.Resolve(source.Url, "toc.json"), null, readBody: true, cancellationToken);
        if (toc.Success && LooksLikeDocfxToc(toc.Body))
        {
            return new KindProbeResult(SourceKind.Docfx, attempts);
        }

        attempts.Add(toc.Success ? $"{toc.Description} (not a DocFX table of contents)" : toc.Description);

        var negotiated = await _fetcher.ProbeAsync(source.Url, MarkdownMediaType, readBody: false, cancellationToken);
        if (negotiated.Success && string.Equals(negotiated.MediaType, MarkdownMediaType, StringComparison.OrdinalIgnoreCase))
        {
            return new KindProbeResult(SourceKind.Negotiated, attempts);
        }

        attempts.Add(negotiated.Success ? $"{negotiated.Description} (answered {negotiated.MediaType ?? "no content type"})" : negotiated.Description);

        var sitemap = await _fetcher.ProbeAsync(ConditionalFetcher.Resolve(source.Url, "sitemap.xml"), null, readBody: true, cancellationToken);
        if (sitemap.Success && LooksLikeSitemap(sitemap.Body))
        {
            return new KindProbeResult(SourceKind.Html, attempts);
        }

        attempts.Add(sitemap.Success ? $"{sitemap.Description} (not a sitemap)" : sitemap.Description);
        return new KindProbeResult(null, attempts);
    }

    private static bool LooksLikeDocfxToc(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var items = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("items", out var property) ? property : root;
            return items.ValueKind == JsonValueKind.Array
                && items.EnumerateArray().Any(item =>
                    item.ValueKind == JsonValueKind.Object && (item.TryGetProperty("name", out _) || item.TryGetProperty("href", out _)));
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool LooksLikeSitemap(string body) =>
        body.Contains("<urlset", StringComparison.Ordinal) || body.Contains("<sitemapindex", StringComparison.Ordinal);
}
