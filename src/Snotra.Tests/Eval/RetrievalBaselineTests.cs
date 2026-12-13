using static VerifyXunit.Verifier;

namespace Snotra.Tests.Eval;

public sealed class RetrievalBaselineTests
{
    private static IReadOnlyList<QueryResult> Run() =>
        new RetrievalEvaluator(EvalFixture.Load().Library).Evaluate(GoldenSet.Queries);

    [Fact]
    public Task The_baseline_report_matches_the_approved_ranking() => Verify(RetrievalReport.Build(Run()));

    [Fact]
    public void The_known_miss_has_no_rank_within_the_top_five()
    {
        var result = Assert.Single(Run(), r => r.Query.Query == "how to register an actor with backoff supervision");

        Assert.True(result.Rank is null or > 5, $"rank was {result.Rank}");
    }
}
