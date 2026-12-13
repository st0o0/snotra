namespace Snotra.Tests.Eval;

/// <summary>Ranking metrics over 1-based ranks; a query without a rank (null) contributes 0.</summary>
internal static class RetrievalMetrics
{
    public static double HitAt(IReadOnlyList<int?> ranks, int k) =>
        ranks.Count == 0 ? 0 : ranks.Count(r => r is { } rank && rank <= k) / (double)ranks.Count;

    public static double MeanReciprocalRank(IReadOnlyList<int?> ranks) =>
        ranks.Count == 0 ? 0 : ranks.Sum(r => r is { } rank ? 1.0 / rank : 0) / ranks.Count;
}
