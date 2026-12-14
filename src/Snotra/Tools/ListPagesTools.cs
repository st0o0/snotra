using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using Snotra.Lookup;
using Snotra.Models;

namespace Snotra.Tools;

[McpServerToolType]
public sealed class ListPagesTools
{
    private readonly DocumentationLibrary _library;

    public ListPagesTools(DocumentationLibrary library)
    {
        _library = library;
    }

    [McpServerTool(Name = "list_pages", ReadOnly = true, Idempotent = true, Destructive = false, OpenWorld = false), Description("List the documentation pages of the loaded sources: title, path and a one-line description, grouped by source and section. Use it to see what documentation exists or to find the exact path for read_page. Cheap: returns no page text. Prefer search_docs when you already know what you are looking for.")]
    public string ListPages(
        [Description("Name of one source to list. Omit to list all loaded sources.")] string? source = null)
    {
        var selection = SourceSelector.Select(_library, source);
        if (selection.Error is not null)
        {
            return OutputLimit.Truncate(selection.Error);
        }

        var selected = selection.Sources;
        if (selected.Count == 0)
        {
            return OutputLimit.Truncate("No sources are loaded. Add a .snotra.json to the project or pass site URLs to the server.");
        }

        var text = new StringBuilder();
        foreach (var docSource in selected)
        {
            var pages = _library.Pages(docSource);
            if (pages is null && !docSource.HasIndex)
            {
                text.AppendLine($"# {docSource.Definition.Name}");
                text.AppendLine("This source has no index. Read its pages by URL with read_page.");
                text.AppendLine();
                continue;
            }

            if (pages is null)
            {
                text.AppendLine($"# {docSource.Definition.Name}");
                text.AppendLine("Not cached yet. Run `snotra refresh` or wait for the server to fetch it.");
                text.AppendLine();
                continue;
            }

            text.AppendLine($"# {docSource.Definition.Name} ({pages.Count} pages)");
            if (docSource.Definition.Description is { } description)
            {
                text.AppendLine(description);
            }

            string? section = null;
            foreach (var page in pages)
            {
                if (page.Section != section)
                {
                    section = page.Section;
                    if (section is not null)
                    {
                        text.AppendLine($"## {section}");
                    }
                }

                text.Append($"- {page.Title} ({page.Path})");
                if (page.Description is not null)
                {
                    text.Append($": {page.Description}");
                }

                text.AppendLine();
            }

            text.AppendLine();
        }

        return OutputLimit.Truncate(text.ToString().TrimEnd());
    }
}
