using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Models;

namespace Snotra.Sources.Kinds.Llms;

public sealed class LlmsSourceKind : IDocSourceKind
{
    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ConditionalFetcher? _fetcher;

    public LlmsSourceKind(SourceStore store, IOptions<SnotraOptions> options, ConditionalFetcher? fetcher = null)
    {
        _store = store;
        _options = options.Value;
        _fetcher = fetcher;
    }

    public SourceKind Kind => SourceKind.Llms;

    public IDocSource Create(SourceDefinition source) => new LlmsSource(source, _store, _options, _fetcher);
}
