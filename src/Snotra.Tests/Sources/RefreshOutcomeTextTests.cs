using Snotra.Models;
using Snotra.Sources;

namespace Snotra.Tests.Sources;

public sealed class RefreshOutcomeTextTests
{
    [Theory]
    [InlineData(RefreshOutcome.Fetched, "fetched")]
    [InlineData(RefreshOutcome.Unchanged, "unchanged")]
    [InlineData(RefreshOutcome.Failed, "failed")]
    public void Every_outcome_maps_to_its_text(RefreshOutcome outcome, string text)
    {
        Assert.Equal(text, RefreshOutcomeText.ToText(outcome));
    }

    [Theory]
    [InlineData(RefreshOutcome.Unknown)]
    [InlineData((RefreshOutcome)99)]
    public void ToText_throws_for_unknown_and_undefined_outcomes(RefreshOutcome outcome)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RefreshOutcomeText.ToText(outcome));
    }
}
