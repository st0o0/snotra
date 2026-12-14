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
    public void Every_fact_literal_occurs_on_its_fixture_page()
    {
        var fixture = EvalFixture.Load();
        var missing = new List<string>();

        foreach (var (task, fact) in AnswerTasks.All.SelectMany(t => t.Facts.Select(f => (t, f))))
        {
            var text = fixture.Library.Find(fact.Source)?.ReadCachedPage(fact.Path);
            if (text is null || !FactText.Contains(text, fact.Literal))
            {
                missing.Add($"{task.Id}: \"{fact.Literal}\" not on {fact.Source} {fact.Path}");
            }
        }

        Assert.Equal([], missing);
    }
}
