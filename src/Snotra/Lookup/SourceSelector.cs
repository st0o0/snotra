using Snotra.Models;

namespace Snotra.Lookup;

internal static class SourceSelector
{
    public static SourceSelection Select(DocumentationLibrary library, string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return new SourceSelection(library.Sources, null);
        }

        var found = library.Find(source);
        return found is null
            ? new SourceSelection([], library.UnknownSourceMessage(source))
            : new SourceSelection([found], null);
    }
}
