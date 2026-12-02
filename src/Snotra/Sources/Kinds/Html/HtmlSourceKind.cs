using Microsoft.Extensions.Options;
using Snotra.Configuration;
using Snotra.Models;

namespace Snotra.Sources.Kinds.Html;

public sealed class HtmlSourceKind : IDocSourceKind
{
    private readonly SourceStore _store;
    private readonly SnotraOptions _options;
    private readonly ConditionalFetcher? _fetcher;

    public HtmlSourceKind(SourceStore store, IOptions<SnotraOptions> options, ConditionalFetcher? fetcher = null)
    {
        _store = store;
        _options = options.Value;
        _fetcher = fetcher;
    }

    public SourceKind Kind => SourceKind.Html;

    public IDocSource Create(SourceDefinition source) => new HtmlSource(source, _store, _options, _fetcher);
}
