namespace Snotra.Models;

public sealed record SourceRefreshResult(SourceDefinition Source, RefreshOutcome Outcome, string? Reason, bool IndexMissing = false);
