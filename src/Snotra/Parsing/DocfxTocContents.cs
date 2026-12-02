using Snotra.Models;

namespace Snotra.Parsing;

/// <summary>What one table of contents holds: the pages it lists and the tables of contents it points to, both as site paths with a leading slash.</summary>
internal sealed record DocfxTocContents(IReadOnlyList<PageEntry> Pages, IReadOnlyList<string> NestedTocs);
