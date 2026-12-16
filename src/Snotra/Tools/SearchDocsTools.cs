using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tools;

[McpServerToolType]
public sealed class SearchDocsTools
{
    private const int MaxLimit = 25;
    private const char HeadingSeparator = ';';

    private readonly DocumentationLibrary _library;

    public SearchDocsTools(DocumentationLibrary library)
    {
        _library = library;
    }

    [McpServerTool(Name = "search_docs", ReadOnly = true, Idempotent = true, Destructive = false, OpenWorld = false), Description("Search the documentation sources with a question or keywords. Returns the best matching sections grouped by page: per page the source and path, one bullet per hit section with its heading and a short excerpt, and a ready `Read:` line. Pages are ordered by the combined relevance of their hit sections (rare words and words in a heading count most). Prefer it over guessing: use it first when you need to know how something is done, then copy the `Read:` call to read all hit sections of that page at once (several headings are separated by `;`). One search per question is usually enough: read a hit before you search again, and do not repeat a query in other words.")]
    public string SearchDocs(
        [Description("A question or keywords, for example 'how do I restart an actor after a failure' or 'sealed records'.")] string query,
        [Description("Name of one source to search. Omit to search all loaded sources.")] string? source = null,
        [Description("Maximum number of sections to return (default 6, at most 25).")] int limit = 6)
    {
        var selection = SourceSelector.Select(_library, source);
        if (selection.Error is not null)
        {
            return OutputLimit.Truncate(selection.Error);
        }

        var selected = selection.Sources;

        var terms = SectionSearch.Terms(query);
        if (terms.Count == 0)
        {
            return OutputLimit.Truncate("The query has no searchable words. Give one or more keywords.");
        }

        var notSearched = selected.Where(s => !s.IsSearchable).ToList();
        var skipped = notSearched.Count == 0
            ? string.Empty
            : "\n\n" + string.Join('\n', notSearched.Select(s =>
                $"Not searched: {s.Definition.Name} (kind {SourceKindText.ToText(s.Kind)} has no searchable index; read its pages with read_page)."));

        var hits = _library.Search(selected, terms, Math.Clamp(limit, 1, MaxLimit));
        if (hits.Count == 0)
        {
            return OutputLimit.Truncate($"No section matches '{query}'. Use list_pages to browse the available pages." + skipped);
        }

        var pages = PageGrouping.Group(hits);
        var text = new StringBuilder();
        text.AppendLine($"Found {hits.Count} section(s) on {pages.Count} page(s) for '{query}':");
        foreach (var page in pages)
        {
            text.AppendLine();
            text.AppendLine($"[{page.Source}] {page.Path}");
            foreach (var hit in page.Sections)
            {
                text.AppendLine($"- {hit.Heading}: {hit.Excerpt}");
            }

            text.AppendLine(ReadCall(page));
        }

        return OutputLimit.Truncate(text.ToString().TrimEnd() + skipped);
    }

    /// <summary>The read_page call for the hit sections of a page. Lead-in hits have no heading to name; a heading with a semicolon cannot be listed beside others.</summary>
    private static string ReadCall(PageHits page)
    {
        var headings = page.Sections.Where(hit => !hit.IsLeadIn).Select(hit => hit.Heading).ToList();
        if (headings.Count > 1)
        {
            headings = [.. headings.Where(heading => !heading.Contains(HeadingSeparator, StringComparison.Ordinal))];
        }

        var call = $"Read: read_page(source: \"{page.Source}\", path: \"{page.Path}\"";
        return headings.Count == 0 ? call + ")" : $"{call}, heading: \"{string.Join("; ", headings)}\")";
    }
}
