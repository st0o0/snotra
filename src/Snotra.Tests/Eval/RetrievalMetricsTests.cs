namespace Snotra.Tests.Eval;

public sealed class RetrievalMetricsTests
{
    [Fact]
    public void Hit_at_1_counts_only_first_place()
    {
        Assert.Equal(0.75, RetrievalMetrics.HitAt([1, 1, 1, null], 1));
    }

    [Fact]
    public void Hit_at_5_counts_ranks_up_to_five_and_ignores_misses()
    {
        Assert.Equal(0.5, RetrievalMetrics.HitAt([1, 3, 6, null], 5));
    }

    [Fact]
    public void Mean_reciprocal_rank_averages_one_over_rank_and_counts_a_miss_as_zero()
    {
        Assert.Equal(0.4375, RetrievalMetrics.MeanReciprocalRank([1, 2, 4, null]));
    }

    [Fact]
    public void No_queries_give_zero()
    {
        Assert.Equal(0, RetrievalMetrics.HitAt([], 1));
        Assert.Equal(0, RetrievalMetrics.MeanReciprocalRank([]));
    }
}
