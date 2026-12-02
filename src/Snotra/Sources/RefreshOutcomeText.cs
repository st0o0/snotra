using Snotra.Models;

namespace Snotra.Sources;

/// <summary>The words of a refresh outcome in the output of <c>snotra refresh</c>.</summary>
internal static class RefreshOutcomeText
{
    public static string ToText(RefreshOutcome outcome) => outcome switch
    {
        RefreshOutcome.Fetched => "fetched",
        RefreshOutcome.Unchanged => "unchanged",
        RefreshOutcome.Failed => "failed",
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "the outcome has no text form")
    };
}
