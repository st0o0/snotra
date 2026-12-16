using System.Globalization;
using System.Text;
using Snotra.Lookup;
using Snotra.Tools;

namespace Snotra.Tests.Eval;

/// <summary>What the search results alone carry for one task: the facts visible in the outputs of the agent queries of the task.</summary>
internal sealed record SearchOnlyResult(AnswerTask Task, int Searches, int Found, int Chars);

/// <summary>
/// Runs the queries a model wrote for each task through search_docs, with no read, and counts the facts of the task that
/// stand in the outputs. It measures what the excerpts show, which the read-following scripted agent hides.
/// </summary>
internal sealed class SearchOnlyEvaluator
{
    private readonly SearchDocsTools _search;

    public SearchOnlyEvaluator(DocumentationLibrary library)
    {
        _search = new SearchDocsTools(library);
    }

    public IReadOnlyList<SearchOnlyResult> Evaluate(IReadOnlyList<AnswerTask> tasks) => [.. tasks.Select(Evaluate)];

    public static string Report(IReadOnlyList<SearchOnlyResult> results)
    {
        var report = new StringBuilder();
        report.AppendLine(string.Create(
            CultureInfo.InvariantCulture,
            $"Facts in the search outputs: {results.Sum(r => r.Found)}/{results.Sum(r => r.Task.Facts.Count)}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Searches: {results.Sum(r => r.Searches)}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Chars: {results.Sum(r => r.Chars)}"));
        report.AppendLine();
        foreach (var result in results)
        {
            report.AppendLine(string.Create(
                CultureInfo.InvariantCulture,
                $"{result.Task.Id} | facts {result.Found}/{result.Task.Facts.Count} | searches {result.Searches} | chars {result.Chars}"));
        }

        return report.ToString();
    }

    private SearchOnlyResult Evaluate(AnswerTask task)
    {
        var queries = AgentQueries.ByTask[task.Id];
        var outputs = queries.Select(query => _search.SearchDocs(query, source: null, limit: ScriptedAgent.SearchLimit)).ToList();
        var text = FactText.Normalize(string.Join('\n', outputs));
        var found = task.Facts.Count(fact => text.Contains(FactText.Normalize(fact.Literal), StringComparison.Ordinal));
        return new SearchOnlyResult(task, queries.Count, found, outputs.Sum(FactText.Length));
    }
}
