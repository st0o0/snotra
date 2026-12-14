using System.Collections.Concurrent;
using Snotra.Models;
using Snotra.Parsing;
using Snotra.Sources;

namespace Snotra.Lookup;

public sealed class DocumentationLibrary
{
    private readonly ActiveSources _sources;
    private readonly DocSourceFactory _factory;
    private readonly SectionIndex _sectionIndex = new();
    private readonly ConcurrentDictionary<string, IDocSource> _docSources = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, IReadOnlyList<PageEntry>> _pages = new(StringComparer.Ordinal);

    public DocumentationLibrary(ActiveSources sources, DocSourceFactory factory)
    {
        _sources = sources;
        _factory = factory;
    }

    public IReadOnlyList<IDocSource> Sources => [.. _sources.Items.Select(Resolve)];

    public IDocSource? Find(string name)
    {
        var definition = _sources.Items.FirstOrDefault(s => string.Equals(s.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
        return definition is null ? null : Resolve(definition);
    }

    public string UnknownSourceMessage(string name) => $"Unknown source '{name}'. {LoadedSources()}";

    public IReadOnlyList<PageEntry>? Pages(IDocSource source)
    {
        var name = source.Definition.Name;
        if (_pages.TryGetValue(name, out var cached))
        {
            return cached;
        }

        var pages = source.ListPages();
        if (pages is not null)
        {
            _pages[name] = pages;
        }

        return pages;
    }

    /// <summary>Places a request for a page: a path inside the named source, or a full URL inside any loaded source (the URL wins over the name).</summary>
    public PageLocation Locate(string source, string path)
    {
        var wanted = path.Trim();
        if (!SourceUrls.IsAbsoluteHttp(wanted, out var url))
        {
            var named = Find(source);
            return named is null ? new PageLocation(null, path, UnknownSourceMessage(source)) : new PageLocation(named, path, null);
        }

        var match = _sources.Items
            .Select(s => (Definition: s, Path: SourceUrls.RelativePath(s.Url, url)))
            .Where(m => m.Path is not null)
            .OrderByDescending(m => m.Definition.Url.AbsolutePath.Length)
            .FirstOrDefault();
        if (match.Path is null)
        {
            return new PageLocation(null, path, $"{wanted} is not inside any loaded source, so nothing was requested. {LoadedSources()}");
        }

        return new PageLocation(Resolve(match.Definition), match.Path, null);
    }

    public Task<PageRead> PageTextAsync(IDocSource source, string path, CancellationToken cancellationToken) =>
        source.ReadPageAsync(path, cancellationToken);

    public void Invalidate(SourceDefinition source)
    {
        _docSources.TryRemove(source.Name, out _);
        _pages.TryRemove(source.Name, out _);
        _sectionIndex.Invalidate(source);
    }

    public IReadOnlyList<SectionHit> Search(IReadOnlyList<IDocSource> sources, IReadOnlyList<string> terms, int limit)
    {
        var sourceNames = new List<string>();
        var sections = new List<IndexedSection>();
        foreach (var source in sources.Where(s => s.IsSearchable))
        {
            var pages = Pages(source);
            if (pages is null)
            {
                continue;
            }

            foreach (var section in _sectionIndex.Sections(source, pages))
            {
                sourceNames.Add(source.Definition.Name);
                sections.Add(section);
            }
        }

        // Rarity and average length come from the sections searched, so a search in one source ranks by that source.
        var statistics = SectionSearch.Statistics(sections, terms);
        return sections
            .Select((section, index) => (Section: section, Source: sourceNames[index], Score: SectionSearch.Score(section, terms, statistics)))
            .Where(candidate => candidate.Score > 0)
            .OrderByDescending(candidate => candidate.Score)
            .Take(limit)
            .Select(candidate => new SectionHit(
                candidate.Source,
                candidate.Section.Page.Path,
                candidate.Section.Section.Level == 0 ? candidate.Section.Page.Title : candidate.Section.Section.Heading,
                SectionSearch.Excerpt(candidate.Section.Section, terms, statistics),
                candidate.Score,
                candidate.Section.Section.Level == 0))
            .ToList();
    }

    internal SectionSelection Sections(string pageText, string headings) => MarkdownSections.ExtractMany(pageText, headings);

    public IReadOnlyList<string> Headings(string pageText) =>
        MarkdownSections.Parse(pageText).Where(s => s.Level > 0).Select(s => s.Heading).ToList();

    private string LoadedSources() => _sources.Items.Count == 0
        ? "No sources are loaded. Add a .snotra.json to the project or pass site URLs to the server."
        : $"Loaded sources: {string.Join(", ", _sources.Items.Select(s => s.Name))}.";

    private IDocSource Resolve(SourceDefinition definition) =>
        _docSources.GetOrAdd(definition.Name, _ => _factory.Create(definition));
}
