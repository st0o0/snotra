namespace Snotra.Sources;

/// <summary>What one probe request found. <see cref="Description"/> says what was asked and how it went.</summary>
internal sealed record ProbeResponse(bool Success, string? MediaType, string Body, string Description);
