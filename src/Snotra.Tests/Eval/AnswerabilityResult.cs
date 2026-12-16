namespace Snotra.Tests.Eval;

internal sealed record AnswerabilityResult(AnswerTask Task, IReadOnlyList<AnswerFact> Missing, int FoundInSearch, int Calls, int RetrievedChars, int BaselineChars)
{
    public int Found => Task.Facts.Count - Missing.Count;

    public bool Answerable => Missing.Count == 0;

    public double Ratio => (double)RetrievedChars / BaselineChars;
}
