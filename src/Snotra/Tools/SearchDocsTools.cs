using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using Snotra.Lookup;
using Snotra.Sources;

namespace Snotra.Tools;

[McpServerToolType]
public sealed class SearchDocsTools
{
    private const int MaxLimit = 25;

    private readonly DocumentationLibrary _library;

    public SearchDocsTools(DocumentationLibrary library)
    {
        _library = library;
    }

    [McpServerTool(Name = "search_docs"), Description("Search the documentation sources with a question or keywords. Returns the best matching sections with source, page path, heading and a short excerpt, ranked by relevance (rare words and words in a heading count most). Prefer it over guessing: use it first when you need to know how something is done, then call read_page with the returned source, path and heading for the full text; to read several sections of one page, pass their headings separated by `;` in one read_page call.")]
    public string SearchDocs(
        [Description("A question or keywords, for example 'how do I restart an actor after a failure' or 'sealed records'.")] string query,
        [Description("Name of one source to search. Omit to search all loaded sources.")] string? source = null,
        [Description("Maximum number of sections to return (default 5, at most 25).")] int limit = 5)
    {
        var selection = SourceSelector.Select(_library, source);
        if (selection.Error is not null)
        {
            return selection.Error;
        }

        var selected = selection.Sources;

        var terms = SectionSearch.Terms(query);
        if (terms.Count == 0)
        {
            return "The query has no searchable words. Give one or more keywords.";
        }

        var notSearched = selected.Where(s => !s.IsSearchable).ToList();
        var skipped = notSearched.Count == 0
            ? string.Empty
            : "\n\n" + string.Join('\n', notSearched.Select(s =>
                $"Not searched: {s.Definition.Name} (kind {SourceKindText.ToText(s.Kind)} has no searchable index; read its pages with read_page)."));

        var hits = _library.Search(selected, terms, Math.Clamp(limit, 1, MaxLimit));
        if (hits.Count == 0)
        {
            return $"No section matches '{query}'. Use list_pages to browse the available pages." + skipped;
        }

        var text = new StringBuilder();
        text.AppendLine($"Found {hits.Count} section(s) for '{query}':");
        foreach (var hit in hits)
        {
            text.AppendLine();
            text.AppendLine($"[{hit.Source}] {hit.Path} - {hit.Heading}");
            text.AppendLine(hit.Excerpt);
        }

        return OutputLimit.Truncate(text.ToString().TrimEnd() + skipped);
    }
}
