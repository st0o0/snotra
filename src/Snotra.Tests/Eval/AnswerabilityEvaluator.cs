namespace Snotra.Tests.Eval;

/// <summary>Runs each task through the scripted agent and measures which facts reached it, at what cost, against the whole-page baseline.</summary>
internal sealed class AnswerabilityEvaluator
{
    private readonly EvalFixture _fixture;
    private readonly ScriptedAgent _agent;

    public AnswerabilityEvaluator(EvalFixture fixture)
    {
        _fixture = fixture;
        _agent = new ScriptedAgent(fixture.Library);
    }

    public async Task<AnswerabilityResult> EvaluateAsync(AnswerTask task, CancellationToken cancellationToken)
    {
        var run = await _agent.RunAsync(task.Prompt, cancellationToken);
        var normalized = FactText.Normalize(run.Text);
        var missing = task.Facts.Where(fact => !normalized.Contains(FactText.Normalize(fact.Literal), StringComparison.Ordinal)).ToList();
        var search = FactText.Normalize(run.SearchText);
        var inSearch = task.Facts.Count(fact => search.Contains(FactText.Normalize(fact.Literal), StringComparison.Ordinal));
        return new AnswerabilityResult(task, missing, inSearch, run.Calls, FactText.Length(run.Text), Baseline(task));
    }

    public async Task<IReadOnlyList<AnswerabilityResult>> EvaluateAsync(IReadOnlyList<AnswerTask> tasks, CancellationToken cancellationToken)
    {
        var results = new List<AnswerabilityResult>();
        foreach (var task in tasks)
        {
            results.Add(await EvaluateAsync(task, cancellationToken));
        }

        return results;
    }

    /// <summary>The least a fetch-whole-files agent reads: the index file of every source the facts come from and every page the facts come from.</summary>
    private int Baseline(AnswerTask task)
    {
        var index = task.Facts.Select(f => f.Source).Distinct(StringComparer.Ordinal).Sum(source => FactText.Length(_fixture.IndexText(source)));
        var pages = task.Facts.Select(f => (f.Source, f.Path)).Distinct().Sum(page => FactText.Length(PageText(page.Source, page.Path)));
        return index + pages;
    }

    private string PageText(string source, string path) =>
        _fixture.Library.Find(source)?.ReadCachedPage(path) ?? throw new InvalidOperationException($"Fixture page {source} {path} is missing.");
}
