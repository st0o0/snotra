using System.Globalization;
using System.Text;

namespace Snotra.Tests.Eval;

internal static class RetrievalReport
{
    public static string Build(IReadOnlyList<QueryResult> results)
    {
        var report = new StringBuilder();
        IReadOnlyList<QueryResult> tuned = [.. results.Where(r => !r.Query.HoldOut)];
        report.AppendLine(Metrics("Overall", tuned));
        foreach (var category in Enum.GetValues<QueryCategory>().Where(c => c != QueryCategory.Unknown))
        {
            report.AppendLine(Metrics(category.ToString(), [.. tuned.Where(r => r.Query.Category == category)]));
        }

        report.AppendLine(Metrics("HoldOut", [.. results.Where(r => r.Query.HoldOut)]));

        report.AppendLine();
        foreach (var result in results)
        {
            var rank = result.Rank is { } r ? r.ToString(CultureInfo.InvariantCulture) : "-";
            var top = result.Top is { } hit ? $"[{hit.Source}] {hit.Path} - {hit.Heading}" : "(no result)";
            report.AppendLine($"{(result.Query.HoldOut ? "HoldOut/" : string.Empty)}{result.Query.Category} | rank {rank} | {result.Query.Query} | {top}");
        }

        return report.ToString();
    }

    private static string Metrics(string name, IReadOnlyList<QueryResult> results)
    {
        var ranks = results.Select(r => r.Rank).ToList();
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{name}: queries={ranks.Count} hit@1={RetrievalMetrics.HitAt(ranks, 1):F3} hit@5={RetrievalMetrics.HitAt(ranks, 5):F3} mrr={RetrievalMetrics.MeanReciprocalRank(ranks):F3}");
    }
}
