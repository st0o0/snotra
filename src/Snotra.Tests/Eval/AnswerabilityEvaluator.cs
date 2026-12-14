using Snotra.Lookup;

namespace Snotra.Tests.Eval;

/// <summary>Runs each task through the scripted agent and measures which facts reached it, at what cost, against the whole-page baseline.</summary>
internal sealed class AnswerabilityEvaluator
{
    private readonly DocumentationLibrary _library;
    private readonly ScriptedAgent _agent;

    public AnswerabilityEvaluator(DocumentationLibrary library)
    {
        _library = library;
        _agent = new ScriptedAgent(library);
    }

    public async Task<AnswerabilityResult> EvaluateAsync(AnswerTask task, CancellationToken cancellationToken)
    {
        var run = await _agent.RunAsync(task.Prompt, cancellationToken);
        var normalized = FactText.Normalize(run.Text);
        var missing = task.Facts.Where(fact => !normalized.Contains(FactText.Normalize(fact.Literal), StringComparison.Ordinal)).ToList();
        return new AnswerabilityResult(task, missing, run.Calls, FactText.Length(run.Text), Baseline(task));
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

    /// <summary>The least a fetch-whole-files agent reads: the llms.txt of every source the facts come from and every page the facts come from.</summary>
    private int Baseline(AnswerTask task)
    {
        var index = task.Facts.Select(f => f.Source).Distinct(StringComparer.Ordinal).Sum(source => FactText.Length(EvalFixture.LlmsText(source)));
        var pages = task.Facts.Select(f => (f.Source, f.Path)).Distinct().Sum(page => FactText.Length(PageText(page.Source, page.Path)));
        return index + pages;
    }

    private string PageText(string source, string path) =>
        _library.Find(source)?.ReadCachedPage(path) ?? throw new InvalidOperationException($"Fixture page {source} {path} is missing.");
}
