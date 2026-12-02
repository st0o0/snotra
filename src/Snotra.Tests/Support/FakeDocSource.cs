using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Support;

internal sealed class FakeDocSource : IDocSource
{
    private readonly Dictionary<string, string> _pages = new(StringComparer.Ordinal);

    public FakeDocSource(SourceDefinition definition, SourceKind kind, bool searchable, bool hasIndex, IReadOnlyList<PageEntry>? index = null)
    {
        Definition = definition;
        Kind = kind;
        IsSearchable = searchable;
        HasIndex = hasIndex;
        Index = index;
    }

    public SourceDefinition Definition { get; }

    public SourceKind Kind { get; }

    public bool IsSearchable { get; }

    public bool HasIndex { get; }

    public IReadOnlyList<PageEntry>? Index { get; }

    public int ListPagesCalls { get; private set; }

    public FakeDocSource WithPage(string path, string markdown)
    {
        _pages[path] = markdown;
        return this;
    }

    public IReadOnlyList<PageEntry>? ListPages()
    {
        ListPagesCalls++;
        return Index;
    }

    public string? ReadCachedPage(string path) => _pages.GetValueOrDefault(path);

    public Task<PageRead> ReadPageAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(PageRead.Of(_pages.GetValueOrDefault(path)));

    public Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new SourceRefreshResult(Definition, RefreshOutcome.Unchanged, "fake"));
}
