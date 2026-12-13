using Snotra.Lookup;

namespace Snotra.Tests.Eval;

/// <summary>Runs a query through the same path as the search_docs tool: terms, then section ranking over all sources.</summary>
internal sealed class RetrievalEvaluator
{
    public const int Cutoff = 10;

    private readonly DocumentationLibrary _library;

    public RetrievalEvaluator(DocumentationLibrary library)
    {
        _library = library;
    }

    public QueryResult Evaluate(GoldenQuery query)
    {
        var terms = SectionSearch.Terms(query.Query);
        var hits = _library.Search(_library.Sources, terms, Cutoff);
        return new QueryResult(query, RankResolver.Rank(hits, query.Targets), hits.Count == 0 ? null : hits[0]);
    }

    public IReadOnlyList<QueryResult> Evaluate(IReadOnlyList<GoldenQuery> queries) => [.. queries.Select(Evaluate)];
}
