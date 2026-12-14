using System.Globalization;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Eval;

public sealed class AnswerabilityBaselineTests
{
    private static Task<IReadOnlyList<AnswerabilityResult>> Run() =>
        new AnswerabilityEvaluator(EvalFixture.Load().Library).EvaluateAsync(AnswerTasks.All, TestContext.Current.CancellationToken);

    [Fact]
    public async Task The_baseline_report_matches_the_approved_answerability() => await Verify(AnswerabilityReport.Build(await Run()));

    [Fact]
    public async Task The_share_of_facts_found_stays_at_or_above_its_floor()
    {
        var results = await Run();

        Assert.True(
            Totals.FoundShare(results) >= 0.680,
            string.Create(CultureInfo.InvariantCulture, $"Facts found share is {Totals.FoundShare(results):F3}, below the floor 0.680"));
    }

    [Fact]
    public async Task The_number_of_answerable_tasks_stays_at_or_above_its_floor()
    {
        var results = await Run();

        Assert.True(
            Totals.Answerable(results) >= 6,
            string.Create(CultureInfo.InvariantCulture, $"Answerable tasks are {Totals.Answerable(results)}, below the floor 6"));
    }

    [Fact]
    public async Task The_retrieved_text_is_smaller_than_the_whole_page_baseline()
    {
        var results = await Run();

        Assert.True(
            Totals.Retrieved(results) < Totals.Baseline(results),
            string.Create(CultureInfo.InvariantCulture, $"Retrieved {Totals.Retrieved(results)} chars, not below the baseline {Totals.Baseline(results)} chars"));
    }
}
