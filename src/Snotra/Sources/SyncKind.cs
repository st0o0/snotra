namespace Snotra.Sources;

internal enum SyncKind
{
    Unknown = 0,
    Fresh = 1,
    NotModified = 2,
    Downloaded = 3,
    Missing = 4,
    Failed = 5
}
