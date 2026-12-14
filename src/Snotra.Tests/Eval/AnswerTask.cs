namespace Snotra.Tests.Eval;

/// <summary>A benchmark task reduced to its prompt and the facts an answer needs.</summary>
internal sealed record AnswerTask(string Id, string Prompt, IReadOnlyList<AnswerFact> Facts);
