using System.ComponentModel;
using ModelContextProtocol.Server;
using Snotra.Lookup;
using Snotra.Sources;

namespace Snotra.Tools;

[McpServerToolType]
public sealed class ReadPageTools
{
    private const int Suggestions = 5;

    private readonly DocumentationLibrary _library;

    public ReadPageTools(DocumentationLibrary library)
    {
        _library = library;
    }

    [McpServerTool(Name = "read_page", ReadOnly = true, Idempotent = true, Destructive = false, OpenWorld = true), Description("Read the markdown of one documentation page, or of selected sections of it when headings are given. Use it after list_pages or search_docs gave you a source and path. Prefer passing headings over reading a whole long page; read all the sections you need from one page in one call. A long section is returned without its sub-sections, followed by their names and sizes: name the ones you need. Very long output is cut off with a notice.")]
    public async Task<string> ReadPage(
        [Description("Source name, as shown by list_pages or search_docs.")] string source,
        [Description("Page path, for example '/csharp/type-design.md', or the full URL of a page inside a loaded source (required for sources without an index).")] string path,
        [Description("Optional heading of a section to return instead of the whole page. Several headings separated by `;` return several sections in one call. Markdown marks such as backticks need not be typed.")] string? heading = null,
        CancellationToken cancellationToken = default)
    {
        var location = _library.Locate(source, path);
        if (location.Source is not { } docSource)
        {
            return OutputLimit.Truncate(location.Error ?? _library.UnknownSourceMessage(source));
        }

        path = location.Path;
        var read = await _library.PageTextAsync(docSource, path, cancellationToken);
        if (read.Text is not { } text)
        {
            return OutputLimit.Truncate(read.Problem is null
                ? PageNotFound(docSource, path)
                : $"Source '{docSource.Definition.Name}' could not read '{path}': {read.Problem}.");
        }

        if (string.IsNullOrWhiteSpace(heading))
        {
            return OutputLimit.Truncate(text);
        }

        var selection = _library.Sections(text, heading);
        var headings = string.Join(", ", _library.Headings(text));
        if (selection.Text is not { } sections)
        {
            return OutputLimit.Truncate($"No section '{heading}' on {path}. Headings on this page: {headings}.");
        }

        if (selection.NotFound.Count > 0)
        {
            var missing = string.Join(", ", selection.NotFound.Select(h => $"'{h}'"));
            sections += $"\n\nNot found: {missing}. Headings on this page: {headings}.";
        }

        return OutputLimit.Truncate(sections);
    }

    private string PageNotFound(IDocSource source, string path)
    {
        var name = source.Definition.Name;
        if (!source.HasIndex)
        {
            return $"Source '{name}' could not read '{path}'. It has no index, so pass the full URL of the page.";
        }

        var pages = _library.Pages(source);
        if (pages is null)
        {
            return $"Source '{name}' is not cached yet. Run `snotra refresh` or wait for the server to fetch it.";
        }

        var closest = PathSuggester.Closest(pages.Select(p => p.Path), path, Suggestions);
        return $"No page '{path}' in source '{name}'. Closest paths:\n" +
            string.Join('\n', closest.Select(p => $"- {p}"));
    }
}
