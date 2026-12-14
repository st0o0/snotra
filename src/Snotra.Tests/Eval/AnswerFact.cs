namespace Snotra.Tests.Eval;

/// <summary>A literal an answer needs, spelled as the named fixture page spells it.</summary>
internal sealed record AnswerFact(string Literal, string Source, string Path);
