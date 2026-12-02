using System.IO.Abstractions.TestingHelpers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class SourceRefreshServiceTests
{
    private static readonly SourceDefinition _site = new("site", new Uri("https://site.example"));

    [Fact]
    public async Task A_newly_stored_kind_invalidates_the_library_even_when_nothing_was_fetched()
    {
        var fs = new MockFileSystem();
        var store = new SourceStore(fs, "C:/cache");
        var handler = new StubHttpMessageHandler();
        handler.ServeNegotiated("https://site.example/", "# Home", "<html></html>");
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));
        var fetcher = KindFactories.Fetcher(new HttpClient(handler), store, time);
        var factory = KindFactories.Factory(store, fetcher);
        var sources = new ActiveSources([_site]);
        var library = new DocumentationLibrary(sources, factory);
        var before = library.Find("site");
        var refresher = new SourceRefresher(factory, new KindProber(fetcher), store, NullLogger<SourceRefresher>.Instance);
        using var service = new SourceRefreshService(refresher, sources, library, factory, NullLogger<SourceRefreshService>.Instance);

        await service.StartAsync(TestContext.Current.CancellationToken);
        await service.ExecuteTask!;

        var after = library.Find("site");
        Assert.Equal(SourceKind.Llms, before!.Kind);
        Assert.Equal(SourceKind.Negotiated, after!.Kind);
    }
}
