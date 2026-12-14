using Snotra.Models;

namespace Snotra.Configuration;

internal static class ServerInstructions
{
    private const string Usage =
        "snotra serves the project's documentation sites (conventions and library docs) from a local cache. " +
        "Use search_docs first when you need to know how something is done, then read_page with the returned source, path and heading for the full text. " +
        "Use list_pages to see what a source covers or to find a page path.";

    /// <summary>The usage text followed by one clause per source, so an agent can pick the source argument and its vocabulary.</summary>
    public static string For(IReadOnlyList<SourceDefinition> sources) =>
        sources.Count == 0
            ? Usage
            : $"{Usage}\n\nLoaded sources:\n{string.Join('\n', sources.Select(Clause))}";

    private static string Clause(SourceDefinition source) =>
        source.Description is null ? $"- {source.Name}" : $"- {source.Name}: {source.Description}";
}
