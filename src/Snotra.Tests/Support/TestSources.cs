using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Sources.Kinds.Llms;

namespace Snotra.Tests.Support;

internal static class TestSources
{
    public static LlmsSource Llms(SourceStore store, SourceDefinition source) =>
        new(source, store, new SnotraOptions());

    public static DocSourceFactory Factory(SourceStore store, ConditionalFetcher? fetcher = null, params IDocSourceKind[] extraKinds) =>
        new([new LlmsSourceKind(store, Options.Create(new SnotraOptions()), fetcher), .. extraKinds], store);
}
