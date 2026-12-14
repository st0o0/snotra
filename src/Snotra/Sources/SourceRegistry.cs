using System.IO.Abstractions;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Snotra.Models;

namespace Snotra.Sources;

public sealed partial class SourceRegistry
{
    private const string ProjectFileName = ".snotra.json";

    private readonly IFileSystem _fileSystem;
    private readonly ILogger<SourceRegistry> _logger;

    public SourceRegistry(IFileSystem fileSystem, ILogger<SourceRegistry>? logger = null)
    {
        _fileSystem = fileSystem;
        _logger = logger ?? NullLogger<SourceRegistry>.Instance;
    }

    public IReadOnlyList<SourceDefinition> Load(string workingDirectory, IReadOnlyList<string>? extraUrls = null)
    {
        var sources = new List<SourceDefinition>();

        var projectFile = FindProjectFile(workingDirectory);
        if (projectFile is not null)
        {
            ReadProjectFile(projectFile, sources);
        }

        if (extraUrls is not null)
        {
            foreach (var url in extraUrls)
            {
                AddArgument(url, sources);
            }
        }

        return sources;
    }

    public string? FindProjectFile(string workingDirectory)
    {
        string? directory = _fileSystem.Path.GetFullPath(workingDirectory);

        while (directory is not null)
        {
            var candidate = _fileSystem.Path.Combine(directory, ProjectFileName);
            if (_fileSystem.File.Exists(candidate))
            {
                return candidate;
            }

            if (IsRepositoryRoot(directory))
            {
                return null;
            }

            directory = _fileSystem.Path.GetDirectoryName(directory);
        }

        return null;
    }

    private bool IsRepositoryRoot(string directory)
    {
        var git = _fileSystem.Path.Combine(directory, ".git");
        return _fileSystem.Directory.Exists(git) || _fileSystem.File.Exists(git);
    }

    private void ReadProjectFile(string path, List<SourceDefinition> sources)
    {
        SnotraProjectFile? file;
        try
        {
            file = JsonSerializer.Deserialize(_fileSystem.File.ReadAllText(path), SnotraJsonContext.Default.SnotraProjectFile);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            Log.UnreadableProjectFile(_logger, path, ex.Message);
            return;
        }

        foreach (var entry in file?.Sources ?? [])
        {
            AddEntry(entry, sources);
        }
    }

    private void AddEntry(SnotraProjectSource entry, List<SourceDefinition> sources)
    {
        if (string.IsNullOrWhiteSpace(entry.Name))
        {
            Log.SkippedEntry(_logger, "(unnamed)", "the entry has no name");
            return;
        }

        var name = entry.Name.Trim();
        if (!TryParseUrl(entry.Url, out var url))
        {
            Log.SkippedEntry(_logger, name, "the URL is missing or not an absolute http or https URL");
            return;
        }

        if (!TryReadOptions(entry, name, out var kind, out var markdown, out var index))
        {
            return;
        }

        if (sources.Exists(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            Log.SkippedEntry(_logger, name, "the name is already used by an earlier entry");
            return;
        }

        if (sources.Exists(s => SameUrl(s.Url, url)))
        {
            Log.SkippedEntry(_logger, name, "the URL is already used by an earlier entry");
            return;
        }

        sources.Add(new SourceDefinition(name, url, kind, markdown, index, CleanPages(entry.Pages), CleanDescription(entry.Description)));
    }

    private bool TryReadOptions(SnotraProjectSource entry, string name, out SourceKind? kind, out Uri? markdown, out Uri? index)
    {
        kind = null;
        markdown = null;
        index = null;

        if (!string.IsNullOrWhiteSpace(entry.Kind))
        {
            if (!SourceKindText.TryParse(entry.Kind, out var parsed))
            {
                Log.SkippedEntry(_logger, name, $"unknown kind '{entry.Kind.Trim()}'");
                return false;
            }

            kind = parsed;
        }

        if (!TryParseOptionalUrl(entry.Markdown, out markdown))
        {
            Log.SkippedEntry(_logger, name, "the markdown URL is not an absolute http or https URL");
            return false;
        }

        if (!TryParseOptionalUrl(entry.Index, out index))
        {
            Log.SkippedEntry(_logger, name, "the index URL is not an absolute http or https URL");
            return false;
        }

        return true;
    }

    private static bool TryParseOptionalUrl(string? value, out Uri? url)
    {
        url = null;
        return string.IsNullOrWhiteSpace(value) || TryParseUrl(value, out url);
    }

    private static string[]? CleanPages(IReadOnlyList<string>? pages)
    {
        var cleaned = (pages ?? []).Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToArray();
        return cleaned.Length == 0 ? null : cleaned;
    }

    private static string? CleanDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private void AddArgument(string argument, List<SourceDefinition> sources)
    {
        if (!TryParseUrl(argument, out var url))
        {
            Log.SkippedArgument(_logger, argument, "it is not an absolute http or https URL");
            return;
        }

        if (sources.Exists(s => SameUrl(s.Url, url)))
        {
            return;
        }

        if (sources.Exists(s => string.Equals(s.Name, url.Host, StringComparison.OrdinalIgnoreCase)))
        {
            Log.SkippedArgument(_logger, argument, "its host name is already used by another source");
            return;
        }

        sources.Add(new SourceDefinition(url.Host, url));
    }

    private static bool TryParseUrl(string? value, out Uri url)
    {
        if (Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var parsed)
            && parsed.Scheme is "http" or "https")
        {
            url = parsed;
            return true;
        }

        url = null!;
        return false;
    }

    private static bool SameUrl(Uri left, Uri right) =>
        string.Equals(left.AbsoluteUri.TrimEnd('/'), right.AbsoluteUri.TrimEnd('/'), StringComparison.Ordinal);

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Warning, Message = "Cannot read project file {Path}: {Error}")]
        public static partial void UnreadableProjectFile(ILogger logger, string path, string error);

        [LoggerMessage(Level = LogLevel.Warning, Message = "Skipping source {Source}: {Reason}")]
        public static partial void SkippedEntry(ILogger logger, string source, string reason);

        [LoggerMessage(Level = LogLevel.Warning, Message = "Skipping argument {Argument}: {Reason}")]
        public static partial void SkippedArgument(ILogger logger, string argument, string reason);
    }
}
