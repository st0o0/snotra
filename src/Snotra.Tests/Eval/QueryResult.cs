using Snotra.Models;

namespace Snotra.Tests.Eval;

internal sealed record QueryResult(GoldenQuery Query, int? Rank, SectionHit? Top);
