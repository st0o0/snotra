using Snotra.Models;

namespace Snotra.Sources;

/// <param name="WrongMediaType">The server answered 200 with a content type the kind does not take, for example a PDF where a page was expected.</param>
internal sealed record FileSync(
    string Path,
    SyncKind Kind,
    FileMetadata? Entry,
    bool HasLocalCopy,
    string? Error,
    bool NotFoundOnServer = false,
    bool WrongMediaType = false);
