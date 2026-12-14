using Snotra.Configuration;
using Snotra.Models;

namespace Snotra.Tests.Configuration;

public sealed class ServerInstructionsTests
{
    private const string Usage =
        "snotra serves the project's documentation sites (conventions and library docs) from a local cache. " +
        "Use search_docs first when you need to know how something is done, then read_page with the returned source, path and heading for the full text. " +
        "Use list_pages to see what a source covers or to find a page path.";

    [Fact]
    public void Sources_are_listed_with_their_description_when_there_is_one()
    {
        var text = ServerInstructions.For(
        [
            new SourceDefinition("terp", new Uri("https://terp.example"), Description: "Terp foundation library"),
            new SourceDefinition("misc", new Uri("https://misc.example")),
        ]);

        Assert.Equal(Usage + "\n\nLoaded sources:\n- terp: Terp foundation library\n- misc", text);
    }

    [Fact]
    public void Without_sources_only_the_usage_text_remains()
    {
        Assert.Equal(Usage, ServerInstructions.For([]));
    }
}
