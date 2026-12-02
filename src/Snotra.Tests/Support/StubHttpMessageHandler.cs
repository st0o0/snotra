using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Snotra.Tests.Support;

internal sealed record RecordedRequest(string Url, string? IfNoneMatch, string? Accept = null);

internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly ConcurrentDictionary<string, Func<RecordedRequest, HttpResponseMessage>> _routes = new(StringComparer.Ordinal);
    private readonly ConcurrentQueue<RecordedRequest> _requests = new();
    private volatile bool _unreachable;

    public IReadOnlyCollection<RecordedRequest> Requests => _requests;

    public void Serve(string url, string body, string? etag = null, string contentType = "text/plain") =>
        _routes[url] = request => ServeBody(request, body, etag, contentType);

    public void ServeNegotiated(string url, string markdown, string html, string? etag = null) =>
        _routes[url] = request => request.Accept == "text/markdown"
            ? ServeBody(request, markdown, etag, "text/markdown")
            : ServeBody(request, html, null, "text/html");

    public void Status(string url, HttpStatusCode status) =>
        _routes[url] = _ => new HttpResponseMessage(status);

    public void Unreachable(string url) =>
        _routes[url] = _ => throw new HttpRequestException("connection refused");

    public void UnreachableEverywhere() => _unreachable = true;

    public void Clear() => _requests.Clear();

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var recorded = new RecordedRequest(
            request.RequestUri!.AbsoluteUri,
            request.Headers.IfNoneMatch.FirstOrDefault()?.ToString(),
            request.Headers.Accept.FirstOrDefault()?.ToString());
        _requests.Enqueue(recorded);

        if (_unreachable)
        {
            throw new HttpRequestException("connection refused");
        }

        if (_routes.TryGetValue(recorded.Url, out var route))
        {
            return Task.FromResult(route(recorded));
        }

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
    }

    private static HttpResponseMessage ServeBody(RecordedRequest request, string body, string? etag, string contentType)
    {
        if (etag is not null && request.IfNoneMatch == etag)
        {
            return new HttpResponseMessage(HttpStatusCode.NotModified);
        }

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, contentType)
        };
        if (etag is not null)
        {
            response.Headers.ETag = EntityTagHeaderValue.Parse(etag);
        }

        return response;
    }
}
