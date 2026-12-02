using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Support;

internal sealed class FakeDocSourceKind : IDocSourceKind
{
    private readonly Dictionary<string, FakeDocSource> _sources = new(StringComparer.Ordinal);

    public FakeDocSourceKind(SourceKind kind)
    {
        Kind = kind;
    }

    public SourceKind Kind { get; }

    public FakeDocSourceKind Add(FakeDocSource source)
    {
        _sources[source.Definition.Name] = source;
        return this;
    }

    public IDocSource Create(SourceDefinition source) => _sources[source.Name];
}
