using Snotra.Models;

namespace Snotra.Sources;

/// <summary>
/// One documentation source of one kind. The first members read the
/// cache only; the last two may use the network.
/// </summary>
public interface IDocSource
{
    SourceDefinition Definition { get; }

    SourceKind Kind { get; }

    /// <summary>True when search can run over <see cref="ListPages"/> and <see cref="ReadCachedPage"/>.</summary>
    bool IsSearchable { get; }

    /// <summary>False when the kind publishes no index, so pages are only read by path or URL.</summary>
    bool HasIndex { get; }

    /// <summary>Cache only. Null when nothing is cached.</summary>
    IReadOnlyList<PageEntry>? ListPages();

    /// <summary>Cache only. Used by search and by kinds that mirror.</summary>
    string? ReadCachedPage(string path);

    /// <summary>May fetch. Kinds that mirror return the cached page.</summary>
    Task<PageRead> ReadPageAsync(string path, CancellationToken cancellationToken);

    /// <summary>May fetch. A no-op for on-demand kinds.</summary>
    Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken);
}
