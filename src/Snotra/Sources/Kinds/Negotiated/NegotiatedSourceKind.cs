using Snotra.Models;

namespace Snotra.Sources.Kinds.Negotiated;

public sealed class NegotiatedSourceKind : IDocSourceKind
{
    private readonly SourceStore _store;
    private readonly ConditionalFetcher? _fetcher;

    public NegotiatedSourceKind(SourceStore store, ConditionalFetcher? fetcher = null)
    {
        _store = store;
        _fetcher = fetcher;
    }

    public SourceKind Kind => SourceKind.Negotiated;

    public IDocSource Create(SourceDefinition source) => new NegotiatedSource(source, _store, _fetcher);
}
