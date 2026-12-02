using System.IO.Abstractions.TestingHelpers;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Support;

internal sealed class CachedLibrary
{
    private const string CacheRoot = "C:/cache";

    private readonly MockFileSystem _fs = new();
    private readonly List<SourceDefinition> _sources = [];

    public static SourceDefinition Rich { get; } = new("rich", new Uri("https://rich.example"));

    public static SourceDefinition Plain { get; } = new("plain", new Uri("https://plain.example"));

    public CachedLibrary WithFixture(string site, SourceDefinition source)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", site);
        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(root, file).Replace(Path.DirectorySeparatorChar, '/');
            Add(source, relative, File.ReadAllText(file));
        }

        return WithSource(source);
    }

    public CachedLibrary WithSource(SourceDefinition source)
    {
        if (!_sources.Contains(source))
        {
            _sources.Add(source);
        }

        return this;
    }

    public CachedLibrary Add(SourceDefinition source, string relativePath, string content)
    {
        _fs.AddFile($"{CacheRoot}/sources/{source.Url.Host}/{relativePath}", new MockFileData(content));
        return WithSource(source);
    }

    public CachedLibrary AddPage(SourceDefinition source, string path, string markdown, string title = "Page")
    {
        var index = $"- [{title}]({path})";
        var existing = _fs.File.Exists($"{CacheRoot}/sources/{source.Url.Host}/llms.txt")
            ? _fs.File.ReadAllText($"{CacheRoot}/sources/{source.Url.Host}/llms.txt") + "\n"
            : string.Empty;
        Add(source, "llms.txt", existing + index);
        return Add(source, $"pages{path}", markdown);
    }

    public DocumentationLibrary Build() =>
        new(new ActiveSources(_sources), TestSources.Factory(new SourceStore(_fs, CacheRoot)));
}
