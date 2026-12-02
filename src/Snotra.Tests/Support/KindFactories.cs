using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Sources;
using Snotra.Sources.Kinds.Docfx;
using Snotra.Sources.Kinds.Html;
using Snotra.Sources.Kinds.Negotiated;

namespace Snotra.Tests.Support;

internal static class KindFactories
{
    public static ConditionalFetcher Fetcher(HttpClient client, SourceStore store, TimeProvider time, SnotraOptions? options = null) =>
        new(client, store, time, Options.Create(options ?? new SnotraOptions()), NullLogger<ConditionalFetcher>.Instance);

    public static DocSourceFactory Factory(SourceStore store, ConditionalFetcher fetcher, ILogger<DocfxSource>? docfxLogger = null, SnotraOptions? snotraOptions = null)
    {
        var options = Options.Create(snotraOptions ?? new SnotraOptions());
        return new DocSourceFactory(
            [
                new Snotra.Sources.Kinds.Llms.LlmsSourceKind(store, options, fetcher),
                new DocfxSourceKind(store, options, docfxLogger, fetcher),
                new NegotiatedSourceKind(store, fetcher),
                new HtmlSourceKind(store, options, fetcher)
            ],
            store);
    }
}
