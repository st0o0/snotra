using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Models;

namespace Snotra.Sources.Kinds.Docfx;

public sealed class DocfxSourceKind : IDocSourceKind
{
    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ILogger<DocfxSource> _logger;
    private readonly ConditionalFetcher? _fetcher;

    public DocfxSourceKind(
        SourceStore store,
        IOptions<SnotraOptions> options,
        ILogger<DocfxSource>? logger = null,
        ConditionalFetcher? fetcher = null)
    {
        _store = store;
        _options = options.Value;
        _logger = logger ?? NullLogger<DocfxSource>.Instance;
        _fetcher = fetcher;
    }

    public SourceKind Kind => SourceKind.Docfx;

    public IDocSource Create(SourceDefinition source) => new DocfxSource(source, _store, _options, _logger, _fetcher);
}
