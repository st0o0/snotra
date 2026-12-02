using Snotra.Models;

namespace Snotra.Sources;

internal sealed record KindProbeResult(SourceKind? Kind, IReadOnlyList<string> Attempts);
