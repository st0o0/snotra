namespace Snotra.Sources.Kinds.Docfx;

/// <summary>A file a DocFX page includes: where it is cached below the source and the URL it is fetched from.</summary>
internal sealed record IncludedFile(string CachePath, Uri Url);
