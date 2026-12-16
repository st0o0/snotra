namespace Snotra.Tests.Eval;

public sealed class AnswerTasksTests
{
    [Fact]
    public void The_tasks_are_T01_to_T12_in_order_and_each_has_a_prompt_and_facts()
    {
        Assert.Equal(
            ["T01", "T02", "T03", "T04", "T05", "T06", "T07", "T08", "T09", "T10", "T11", "T12"],
            AnswerTasks.All.Select(t => t.Id));
        Assert.Equal([], AnswerTasks.All.Where(t => string.IsNullOrWhiteSpace(t.Prompt) || t.Facts.Count == 0).Select(t => t.Id));
    }

    [Fact]
    public void The_docfx_tasks_are_D01_to_D06_in_order_and_each_has_a_prompt_and_facts()
    {
        Assert.Equal(["D01", "D02", "D03", "D04", "D05", "D06"], AnswerTasks.Docfx.Select(t => t.Id));
        Assert.Equal([], AnswerTasks.Docfx.Where(t => string.IsNullOrWhiteSpace(t.Prompt) || t.Facts.Count == 0).Select(t => t.Id));
    }

    [Fact]
    public void Every_fact_literal_occurs_on_its_fixture_page() =>
        Assert.Equal([], MissingLiterals(EvalFixture.Load(), AnswerTasks.All));

    [Fact]
    public void Every_fact_literal_of_the_docfx_tasks_occurs_on_its_fixture_page() =>
        Assert.Equal([], MissingLiterals(EvalFixture.LoadDocfx(), AnswerTasks.Docfx));

    private static List<string> MissingLiterals(EvalFixture fixture, IReadOnlyList<AnswerTask> tasks)
    {
        var missing = new List<string>();

        foreach (var (task, fact) in tasks.SelectMany(t => t.Facts.Select(f => (t, f))))
        {
            var text = fixture.Library.Find(fact.Source)?.ReadCachedPage(fact.Path);
            if (text is null || !FactText.Contains(text, fact.Literal))
            {
                missing.Add($"{task.Id}: \"{fact.Literal}\" not on {fact.Source} {fact.Path}");
            }
        }

        return missing;
    }
}
