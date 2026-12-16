using System.Text;
using System.Text.RegularExpressions;
using Snotra.Lookup;
using Snotra.Tools;

namespace Snotra.Tests.Eval;

/// <summary>
/// An agent without a model: one search over all sources with the task text, then the hit sections of the first pages,
/// read with the arguments of the <c>Read:</c> line the search output hands over. It runs the real tool classes, so a change to
/// search, to the output or to the heading selection changes what it retrieves.
/// </summary>
internal sealed partial class ScriptedAgent
{
    /// <summary>The sections a search asks for: the default of the search_docs tool.</summary>
    public const int SearchLimit = 6;

    /// <summary>How many of the pages named by the search output are read.</summary>
    public const int PagesRead = 2;

    private readonly SearchDocsTools _search;
    private readonly ReadPageTools _read;

    public ScriptedAgent(DocumentationLibrary library)
    {
        _search = new SearchDocsTools(library);
        _read = new ReadPageTools(library);
    }

    public async Task<AgentRun> RunAsync(string prompt, CancellationToken cancellationToken)
    {
        var searchOutput = _search.SearchDocs(prompt, source: null, limit: SearchLimit);
        var reads = ReadLines(searchOutput).Take(PagesRead).ToList();

        var text = new StringBuilder(searchOutput);
        foreach (var read in reads)
        {
            text.AppendLine();
            text.Append(await _read.ReadPage(read.Source, read.Path, read.Heading, cancellationToken));
        }

        return new AgentRun(reads, searchOutput, text.ToString());
    }

    private static IEnumerable<AgentReadCall> ReadLines(string searchOutput) =>
        ReadLine().Matches(searchOutput).Select(match => new AgentReadCall(
            match.Groups["source"].Value,
            match.Groups["path"].Value,
            match.Groups["heading"].Success ? match.Groups["heading"].Value : null));

    [GeneratedRegex("""^Read: read_page\(source: "(?<source>[^"]*)", path: "(?<path>[^"]*)"(?:, heading: "(?<heading>.*)")?\)\s*$""", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex ReadLine();
}
