namespace Snotra.Tests.Eval;

public sealed class SearchOnlyBaselineTests
{
    [Fact]
    public void Every_task_has_agent_queries()
    {
        var ids = AnswerTasks.All.Concat(AnswerTasks.Docfx).Select(t => t.Id).ToList();

        Assert.Equal(ids.Order(StringComparer.Ordinal), AgentQueries.ByTask.Keys.Order(StringComparer.Ordinal));
        Assert.Equal([], AgentQueries.ByTask.Where(q => q.Value.Count == 0 || q.Value.Any(string.IsNullOrWhiteSpace)).Select(q => q.Key));
    }

    [Fact]
    public async Task The_search_only_report_matches_the_approved_report() =>
        await Verify(SearchOnlyEvaluator.Report(new SearchOnlyEvaluator(EvalFixture.Load().Library).Evaluate(AnswerTasks.All)));

    [Fact]
    public async Task The_docfx_search_only_report_matches_the_approved_report() =>
        await Verify(SearchOnlyEvaluator.Report(new SearchOnlyEvaluator(EvalFixture.LoadDocfx().Library).Evaluate(AnswerTasks.Docfx)));
}
