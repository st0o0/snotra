using Snotra.Lookup;
using Snotra.Models;
using Snotra.Parsing;
using Snotra.Tests.Support;

namespace Snotra.Tests.Eval;

/// <summary>The frozen anvil and terp documentation under Fixtures/eval, served through FakeDocSource so only file access is replaced.</summary>
internal sealed class EvalFixture
{
    private static readonly string[] _sourceNames = ["anvil", "terp"];

    private EvalFixture(IReadOnlyList<FakeDocSource> sources)
    {
        Sources = sources;
        Library = FakeLibrary.Build([.. sources]);
    }

    public IReadOnlyList<FakeDocSource> Sources { get; }

    public DocumentationLibrary Library { get; }

    /// <summary>The text of the llms.txt of a source, what an agent that fetches whole files reads first.</summary>
    public static string LlmsText(string source) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "eval", source, "llms.txt"));

    public static EvalFixture Load()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "eval");
        return new EvalFixture([.. _sourceNames.Select(name => LoadSource(root, name))]);
    }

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
