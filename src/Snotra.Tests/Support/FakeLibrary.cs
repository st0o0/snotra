using System.IO.Abstractions.TestingHelpers;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Support;

internal static class FakeLibrary
{
    public static DocumentationLibrary Build(params FakeDocSource[] sources)
    {
        var kind = new FakeDocSourceKind(SourceKind.Negotiated);
        foreach (var source in sources)
        {
            kind.Add(source);
        }

        var store = new SourceStore(new MockFileSystem(), "C:/cache");
        var factory = TestSources.Factory(store, null, kind);
        return new DocumentationLibrary(new ActiveSources([.. sources.Select(s => s.Definition)]), factory);
    }

    public static SourceDefinition Definition(string name) => new(name, new Uri($"https://{name}.example"), SourceKind.Negotiated);
}
