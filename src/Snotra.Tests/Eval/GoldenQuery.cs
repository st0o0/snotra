namespace Snotra.Tests.Eval;

internal sealed record GoldenQuery(string Query, QueryCategory Category, IReadOnlyList<GoldenTarget> Targets, bool HoldOut = false);
