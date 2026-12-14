namespace Snotra.Tests.Eval;

internal sealed record AgentReadCall(string Source, string Path, string? Heading);

/// <summary>What the scripted agent did and received for one task. <paramref name="Text"/> is the search output plus the read outputs.</summary>
internal sealed record AgentRun(IReadOnlyList<AgentReadCall> Reads, string Text)
{
    /// <summary>One search plus the reads.</summary>
    public int Calls => 1 + Reads.Count;
}
