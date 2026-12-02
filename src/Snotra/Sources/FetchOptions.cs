namespace Snotra.Sources;

/// <summary>How one file is fetched when it is not simply the site-relative path with default headers.</summary>
/// <param name="RemoteUrl">Absolute URL to request instead of the path below the source's base URL.</param>
/// <param name="Accept">Value of the Accept header.</param>
/// <param name="RequiredMediaTypes">A 200 answer with any other content type counts as unavailable and is not stored. The first entry names the expected kind of content in the message.</param>
/// <param name="Transform">Turns the decoded response body into the text that is cached, for kinds that store something other than what the server sent.</param>
internal sealed record FetchOptions(
    Uri? RemoteUrl = null,
    string? Accept = null,
    IReadOnlyList<string>? RequiredMediaTypes = null,
    Func<string, string>? Transform = null);
