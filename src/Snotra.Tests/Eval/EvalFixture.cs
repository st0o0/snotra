using Snotra.Lookup;
using Snotra.Models;
using Snotra.Parsing;
using Snotra.Tests.Support;

namespace Snotra.Tests.Eval;

/// <summary>
/// Frozen documentation served through FakeDocSource so only file access is replaced: anvil and terp under Fixtures/eval,
/// and apart from them the akka pages of the docfx task set under Fixtures/eval-docfx.
/// </summary>
internal sealed class EvalFixture
{
    private readonly string _root;

    private EvalFixture(string root, IReadOnlyList<string> sourceNames)
    {
        _root = root;
        Sources = [.. sourceNames.Select(name => LoadSource(root, name))];
        Library = FakeLibrary.Build([.. Sources]);
    }

    public IReadOnlyList<FakeDocSource> Sources { get; }

    public DocumentationLibrary Library { get; }

    /// <summary>The text of the index file of a source, what an agent that fetches whole files reads first.</summary>
    public string IndexText(string source) => File.ReadAllText(Path.Combine(_root, source, "llms.txt"));

    public static EvalFixture Load() => new(Path.Combine(AppContext.BaseDirectory, "Fixtures", "eval"), ["anvil", "terp"]);

    /// <summary>The akka pages alone, so that their sections do not enter the ranking of the anvil and terp evaluation.</summary>
    public static EvalFixture LoadDocfx() => new(Path.Combine(AppContext.BaseDirectory, "Fixtures", "eval-docfx"), ["akka"]);

    private static FakeDocSource LoadSource(string root, string name)
    {
        var directory = Path.Combine(root, name);
        var index = LlmsPageIndex.Parse(File.ReadAllText(Path.Combine(directory, "llms.txt")));
        var source = new FakeDocSource(FakeLibrary.Definition(name), SourceKind.Negotiated, searchable: true, hasIndex: true, index);
        foreach (var page in index)
        {
            var file = Path.Combine(directory, "pages", page.Path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(file))
            {
                source.WithPage(page.Path, File.ReadAllText(file));
            }
        }

        return source;
    }
}
