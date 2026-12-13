using System.Globalization;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Eval;

public sealed class RetrievalBaselineTests
{
    private static IReadOnlyList<QueryResult> Run() =>
        new RetrievalEvaluator(EvalFixture.Load().Library).Evaluate(GoldenSet.Queries);

    [Fact]
    public Task The_baseline_report_matches_the_approved_ranking() => Verify(RetrievalReport.Build(Run()));

    [Fact]
    public void The_known_miss_is_found_within_the_top_five()
    {
        var result = Assert.Single(Run(), r => r.Query.Query == "how to register an actor with backoff supervision");

        var rank = Assert.NotNull(result.Rank);
        Assert.InRange(rank, 1, 5);
    }

    [Theory]
    [InlineData(QueryCategory.Keyword, 1, 0.600)]
    [InlineData(QueryCategory.Keyword, 5, 1.000)]
    [InlineData(QueryCategory.NaturalLanguage, 5, 0.700)]
    [InlineData(QueryCategory.CrossSource, 5, 0.625)]
    [InlineData(QueryCategory.Paraphrase, 5, 0.300)]
    public void A_category_stays_at_or_above_its_floor(QueryCategory category, int k, double floor)
    {
        IReadOnlyList<int?> ranks = [.. Run().Where(r => !r.Query.HoldOut && r.Query.Category == category).Select(r => r.Rank)];

        AssertFloor(category.ToString(), k, floor, RetrievalMetrics.HitAt(ranks, k));
    }

    [Fact]
    public void The_overall_hit_at_five_stays_at_or_above_its_floor()
    {
        IReadOnlyList<int?> ranks = [.. Run().Where(r => !r.Query.HoldOut).Select(r => r.Rank)];

        AssertFloor("Overall", 5, 0.700, RetrievalMetrics.HitAt(ranks, 5));
    }

    private static void AssertFloor(string name, int k, double floor, double measured) =>
        Assert.True(
            measured >= floor,
            string.Create(CultureInfo.InvariantCulture, $"{name} hit@{k} is {measured:F3}, below the floor {floor:F3}"));
}
