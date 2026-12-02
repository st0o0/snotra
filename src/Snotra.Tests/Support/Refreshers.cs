using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Sources;

namespace Snotra.Tests.Support;

internal static class Refreshers
{
    public static SourceRefresher Create(
        HttpClient httpClient,
        SourceStore store,
        TimeProvider time,
        ILogger<ConditionalFetcher>? fetcherLogger = null)
    {
        var options = Options.Create(new SnotraOptions());
        var fetcher = new ConditionalFetcher(httpClient, store, time, options, fetcherLogger ?? NullLogger<ConditionalFetcher>.Instance);
        return new SourceRefresher(KindFactories.Factory(store, fetcher), new KindProber(fetcher), store, NullLogger<SourceRefresher>.Instance);
    }
}
