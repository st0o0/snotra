using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Models;

namespace Snotra.Sources;

public sealed partial class ConditionalFetcher
{
    private readonly HttpClient _httpClient;
    private readonly SourceStore _store;
    private readonly TimeProvider _timeProvider;
    private readonly SnotraOptions _options;
    private readonly ILogger<ConditionalFetcher> _logger;

    public ConditionalFetcher(
        HttpClient httpClient,
        SourceStore store,
        TimeProvider timeProvider,
        IOptions<SnotraOptions> options,
        ILogger<ConditionalFetcher> logger)
    {
        _httpClient = httpClient;
        _store = store;
        _timeProvider = timeProvider;
        _options = options.Value;
        _logger = logger;
    }

    internal DateTimeOffset Now => _timeProvider.GetUtcNow();

    internal async Task<FileSync> SyncFileAsync(
        SourceDefinition source,
        string relativePath,
        bool optional,
        IReadOnlyDictionary<string, FileMetadata> known,
        DateTimeOffset now,
        CancellationToken cancellationToken,
        string? remotePath = null,
        FetchOptions? options = null)
    {
        var localPath = _store.FilePath(source, relativePath);
        var hasLocalCopy = _store.FileExists(localPath);
        known.TryGetValue(relativePath, out var entry);

        if (entry is not null && now - entry.FetchedAt < _options.Freshness && (entry.NotFound || hasLocalCopy))
        {
            return new FileSync(relativePath, SyncKind.Fresh, entry, hasLocalCopy, null);
        }

        var url = options?.RemoteUrl ?? new Uri(WithTrailingSlash(source.Url), remotePath ?? relativePath);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (options?.Accept is { } accept)
        {
            request.Headers.TryAddWithoutValidation("Accept", accept);
        }

        if (hasLocalCopy && entry?.ETag is { } etag)
        {
            request.Headers.TryAddWithoutValidation("If-None-Match", etag);
        }

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            return await HandleResponseAsync(source, response, url, relativePath, localPath, optional, entry, hasLocalCopy, now, options, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return Failure(source, relativePath, entry, hasLocalCopy, ex.Message);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            return Failure(source, relativePath, entry, hasLocalCopy, $"request timed out ({ex.Message})");
        }
    }

    private async Task<FileSync> HandleResponseAsync(
        SourceDefinition source,
        HttpResponseMessage response,
        Uri url,
        string relativePath,
        string localPath,
        bool optional,
        FileMetadata? entry,
        bool hasLocalCopy,
        DateTimeOffset now,
        FetchOptions? options,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NotModified && hasLocalCopy && entry is not null)
        {
            return new FileSync(relativePath, SyncKind.NotModified, entry with { FetchedAt = now }, true, null);
        }

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var unavailable = UnexpectedMediaType(response, options);
            if (unavailable is not null)
            {
                return Failure(source, relativePath, entry, hasLocalCopy, unavailable, wrongMediaType: true);
            }

            var bytes = options?.Transform is { } transform
                ? Encoding.UTF8.GetBytes(transform(await response.Content.ReadAsStringAsync(cancellationToken)))
                : await response.Content.ReadAsByteArrayAsync(cancellationToken);
            _store.WriteAtomic(localPath, bytes);
            var metadata = new FileMetadata(response.Headers.ETag?.ToString(), now);
            return new FileSync(relativePath, SyncKind.Downloaded, metadata, true, null);
        }

        if (response.StatusCode == HttpStatusCode.NotFound && optional)
        {
            if (hasLocalCopy)
            {
                _store.DeleteFile(localPath);
            }

            var missing = new FileMetadata(null, now, NotFound: true);
            return new FileSync(relativePath, hasLocalCopy ? SyncKind.Downloaded : SyncKind.Missing, missing, false, null);
        }

        var error = $"{(int)response.StatusCode} {response.ReasonPhrase} for {url}";
        return Failure(source, relativePath, entry, hasLocalCopy, error, response.StatusCode == HttpStatusCode.NotFound);
    }

    private static string? UnexpectedMediaType(HttpResponseMessage response, FetchOptions? options)
    {
        if (options?.RequiredMediaTypes is not { Count: > 0 } required)
        {
            return null;
        }

        var actual = response.Content.Headers.ContentType?.MediaType;
        if (required.Any(r => string.Equals(actual, r, StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        var label = required[0][(required[0].IndexOf('/', StringComparison.Ordinal) + 1)..];
        return $"not available as {label} (the server answered {actual ?? "no content type"})";
    }

    private FileSync Failure(SourceDefinition source, string relativePath, FileMetadata? entry, bool hasLocalCopy, string error, bool notFound = false, bool wrongMediaType = false)
    {
        Log.FileFailed(_logger, source.Name, relativePath, error);
        return new FileSync(relativePath, SyncKind.Failed, entry, hasLocalCopy, error, notFound, wrongMediaType);
    }

    internal async Task<ProbeResponse> ProbeAsync(Uri url, string? accept, bool readBody, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (accept is not null)
        {
            request.Headers.TryAddWithoutValidation("Accept", accept);
        }

        var asked = accept is null ? url.AbsoluteUri : $"{url.AbsoluteUri} (Accept: {accept})";
        try
        {
            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new ProbeResponse(false, null, string.Empty, $"{asked}: {(int)response.StatusCode} {response.ReasonPhrase}");
            }

            var body = readBody ? await response.Content.ReadAsStringAsync(cancellationToken) : string.Empty;
            return new ProbeResponse(true, response.Content.Headers.ContentType?.MediaType, body, $"{asked}: 200");
        }
        catch (HttpRequestException ex)
        {
            return new ProbeResponse(false, null, string.Empty, $"{asked}: {ex.Message}");
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            return new ProbeResponse(false, null, string.Empty, $"{asked}: request timed out ({ex.Message})");
        }
    }

    internal static Uri Resolve(Uri baseUrl, string relativePath) => new(WithTrailingSlash(baseUrl), relativePath);

    private static Uri WithTrailingSlash(Uri url) =>
        url.AbsolutePath.EndsWith('/') ? url : new Uri(url.AbsoluteUri + "/");

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Warning, Message = "Could not fetch {Path} of source {Source}, keeping any cached copy: {Error}")]
        public static partial void FileFailed(ILogger logger, string source, string path, string error);
    }
}
