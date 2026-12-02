using Snotra.Models;

namespace Snotra.Sources;

public sealed class DocSourceFactory
{
    private readonly Dictionary<SourceKind, IDocSourceKind> _kinds;
    private readonly SourceStore _store;

    public DocSourceFactory(IEnumerable<IDocSourceKind> kinds, SourceStore store)
    {
        _kinds = kinds.ToDictionary(k => k.Kind);
        _store = store;
    }

    public bool Supports(SourceKind kind) => _kinds.ContainsKey(kind);

    /// <summary>The kind named in the project file, else the one a probe stored; null when the source still has to be probed.</summary>
    public SourceKind? ResolveKind(SourceDefinition source) => source.Kind ?? _store.ReadMetadata(source)?.Kind;

    /// <summary>A source that was never probed is read as llms, which is what every cache from before kinds holds.</summary>
    public IDocSource Create(SourceDefinition source) => Create(source, ResolveKind(source) ?? SourceKind.Llms);

    /// <summary>A kind this build does not register (a stale name in a cache) is read as llms, like a cache from before kinds.</summary>
    public IDocSource Create(SourceDefinition source, SourceKind kind) =>
        (_kinds.TryGetValue(kind, out var factory) ? factory : _kinds[SourceKind.Llms]).Create(source);
}
