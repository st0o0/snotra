using System.Globalization;
using System.Text;

namespace Snotra.Tests.Eval;

internal static class AnswerabilityReport
{
    public static string Build(IReadOnlyList<AnswerabilityResult> results)
    {
        var report = new StringBuilder();
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Answerable tasks: {Totals.Answerable(results)}/{results.Count}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Facts found: {Totals.Found(results)}/{Totals.Facts(results)} ({Totals.FoundShare(results):F3})"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Facts in the search output alone: {Totals.FoundInSearch(results)}/{Totals.Facts(results)}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Retrieved chars: {Totals.Retrieved(results)}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Baseline chars: {Totals.Baseline(results)}"));
        report.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Ratio: {Totals.Ratio(results):F2}"));
        report.AppendLine();
        foreach (var result in results)
        {
            var missing = result.Missing.Count == 0 ? "-" : string.Join("; ", result.Missing.Select(f => $"\"{f.Literal}\" ({f.Source} {f.Path})"));
            report.AppendLine(string.Create(
                CultureInfo.InvariantCulture,
                $"{result.Task.Id} | facts {result.Found}/{result.Task.Facts.Count} | in search {result.FoundInSearch} | missing: {missing} | calls {result.Calls} | retrieved {result.RetrievedChars} | baseline {result.BaselineChars} | ratio {result.Ratio:F2}"));
        }

        return report.ToString();
    }
}

internal static class Totals
{
    public static int Answerable(IReadOnlyList<AnswerabilityResult> results) => results.Count(r => r.Answerable);

    public static int Facts(IReadOnlyList<AnswerabilityResult> results) => results.Sum(r => r.Task.Facts.Count);

    public static int Found(IReadOnlyList<AnswerabilityResult> results) => results.Sum(r => r.Found);

    public static double FoundShare(IReadOnlyList<AnswerabilityResult> results) => (double)Found(results) / Facts(results);

    public static int FoundInSearch(IReadOnlyList<AnswerabilityResult> results) => results.Sum(r => r.FoundInSearch);

    public static int Retrieved(IReadOnlyList<AnswerabilityResult> results) => results.Sum(r => r.RetrievedChars);

    public static int Baseline(IReadOnlyList<AnswerabilityResult> results) => results.Sum(r => r.BaselineChars);

    public static double Ratio(IReadOnlyList<AnswerabilityResult> results) => (double)Retrieved(results) / Baseline(results);
}
