using System.Collections.Concurrent;
using Snotra.Models;
using Snotra.Parsing;
using Snotra.Sources;

namespace Snotra.Lookup;

internal sealed class SectionIndex
{
    private readonly ConcurrentDictionary<string, IReadOnlyList<IndexedSection>> _bySource = new(StringComparer.Ordinal);

    public IReadOnlyList<IndexedSection> Sections(IDocSource source, IReadOnlyList<PageEntry> pages)
    {
        var name = source.Definition.Name;
        if (_bySource.TryGetValue(name, out var cached))
        {
            return cached;
        }

        var built = Build(source, pages);
        _bySource[name] = built;
        return built;
    }

    public void Invalidate(SourceDefinition source) => _bySource.TryRemove(source.Name, out _);

    private static List<IndexedSection> Build(IDocSource source, IReadOnlyList<PageEntry> pages)
    {
        var sections = new List<IndexedSection>();
        foreach (var page in pages)
        {
            var text = source.ReadCachedPage(page.Path);
            if (text is null)
            {
                continue;
            }

            foreach (var section in MarkdownSections.Parse(text))
            {
                sections.Add(SectionSearch.Index(page, section));
            }
        }

        return sections;
    }
}
