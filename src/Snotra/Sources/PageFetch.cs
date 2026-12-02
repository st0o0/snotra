namespace Snotra.Sources;

/// <summary>One page of a mirror: the cache file it lands in and, when it differs, where it comes from.</summary>
internal sealed record PageFetch(string RelativePath, string? RemotePath = null, FetchOptions? Options = null);
