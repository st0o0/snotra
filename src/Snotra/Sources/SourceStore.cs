using System.IO.Abstractions;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Snotra.Models;

namespace Snotra.Sources;

public sealed partial class SourceStore
{
    internal const string MetadataFileName = "meta.json";
    internal const string PagesDirectoryName = "pages";

    private readonly IFileSystem _fileSystem;
    private readonly string _cacheRoot;
    private readonly ILogger<SourceStore> _logger;

    public SourceStore(IFileSystem fileSystem, string cacheRoot, ILogger<SourceStore>? logger = null)
    {
        _fileSystem = fileSystem;
        _cacheRoot = cacheRoot;
        _logger = logger ?? NullLogger<SourceStore>.Instance;
    }

    internal bool FileExists(string path) => _fileSystem.File.Exists(path);

    internal void DeleteFile(string path)
    {
        if (_fileSystem.File.Exists(path))
        {
            _fileSystem.File.Delete(path);
        }
    }

    internal void WriteAtomic(string path, byte[] bytes)
    {
        if (_fileSystem.Directory.Exists(path))
        {
            throw new IOException($"Cannot write file {path}: a directory with that name exists.");
        }

        _fileSystem.Directory.CreateDirectory(_fileSystem.Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        _fileSystem.File.WriteAllBytes(temporary, bytes);
        _fileSystem.File.Move(temporary, path, overwrite: true);
    }

    internal string SourceDirectory(SourceDefinition source) =>
        _fileSystem.Path.Combine(_cacheRoot, "sources", source.Url.Host);

    internal string FilePath(SourceDefinition source, string relativePath) =>
        _fileSystem.Path.Combine(SourceDirectory(source), relativePath);

    internal string PageFilePath(SourceDefinition source, string normalizedPagePath) =>
        FilePath(source, $"{PagesDirectoryName}/{normalizedPagePath.TrimStart('/')}");

    internal static string? NormalizePagePath(string pagePath)
    {
        var path = pagePath.Trim();
        var cut = path.IndexOfAny(['?', '#']);
        if (cut >= 0)
        {
            path = path[..cut];
        }

        path = "/" + path.Replace('\\', '/').TrimStart('/');
        return path.Length == 1 || path.Split('/').Contains("..") ? null : path;
    }

    internal string? ReadFile(SourceDefinition source, string relativePath) => ReadText(FilePath(source, relativePath));

    internal SourceMetadata? ReadMetadata(SourceDefinition source)
    {
        var json = ReadFile(source, MetadataFileName);
        if (json is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize(json, SnotraJsonContext.Default.SourceMetadata);
        }
        catch (JsonException ex)
        {
            Log.CorruptMetadata(_logger, source.Name, ex.Message);
            return null;
        }
    }

    internal void WriteMetadata(SourceDefinition source, SourceMetadata metadata) =>
        WriteAtomic(
            FilePath(source, MetadataFileName),
            JsonSerializer.SerializeToUtf8Bytes(metadata, SnotraJsonContext.Default.SourceMetadata));

    internal string? ReadText(string path)
    {
        try
        {
            return _fileSystem.File.Exists(path) ? _fileSystem.File.ReadAllText(path) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.UnreadableFile(_logger, path, ex.Message);
            return null;
        }
    }

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Warning, Message = "Corrupt cache metadata for source {Source}, ignoring: {Error}")]
        public static partial void CorruptMetadata(ILogger logger, string source, string error);

        [LoggerMessage(Level = LogLevel.Warning, Message = "Cannot read cached file {Path}: {Error}")]
        public static partial void UnreadableFile(ILogger logger, string path, string error);
    }
}
