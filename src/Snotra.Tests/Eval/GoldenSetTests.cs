namespace Snotra.Tests.Eval;

public sealed class GoldenSetTests
{
    [Theory]
    [InlineData(QueryCategory.Keyword)]
    [InlineData(QueryCategory.NaturalLanguage)]
    [InlineData(QueryCategory.Paraphrase)]
    [InlineData(QueryCategory.CrossSource)]
    public void Every_category_has_at_least_five_queries(QueryCategory category)
    {
        Assert.True(GoldenSet.Queries.Count(q => q.Category == category && !q.HoldOut) >= 5, $"{category} has fewer than 5 queries");
    }

    [Fact]
    public void The_set_has_between_thirty_and_forty_queries_and_none_without_category_or_target()
    {
        Assert.InRange(GoldenSet.Queries.Count(q => !q.HoldOut), 30, 40);
        Assert.Equal([], GoldenSet.Queries.Where(q => q.Category == QueryCategory.Unknown || q.Targets.Count == 0).Select(q => q.Query));
    }

    [Theory]
    [InlineData(QueryCategory.Keyword)]
    [InlineData(QueryCategory.NaturalLanguage)]
    [InlineData(QueryCategory.Paraphrase)]
    [InlineData(QueryCategory.CrossSource)]
    public void Every_category_has_at_least_two_hold_out_queries(QueryCategory category)
    {
        Assert.True(GoldenSet.Queries.Count(q => q.Category == category && q.HoldOut) >= 2, $"{category} has fewer than 2 hold-out queries");
    }

    [Fact]
    public void There_are_at_least_ten_hold_out_queries()
    {
        Assert.True(GoldenSet.Queries.Count(q => q.HoldOut) >= 10, $"only {GoldenSet.Queries.Count(q => q.HoldOut)} hold-out queries");
    }

    [Fact]
    public void Query_texts_are_unique()
    {
        Assert.Equal(GoldenSet.Queries.Count, GoldenSet.Queries.Select(q => q.Query).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Every_target_exists_in_the_fixture()
    {
        var fixture = EvalFixture.Load();
        var missing = new List<string>();

        foreach (var target in GoldenSet.Queries.SelectMany(q => q.Targets).Distinct())
        {
            var source = fixture.Library.Find(target.Source);
            var text = source?.ReadCachedPage(target.Path);
            if (text is null)
            {
                missing.Add($"{target.Source} {target.Path}");
            }
            else if (target.Heading is not null && !fixture.Library.Headings(text).Contains(target.Heading, StringComparer.OrdinalIgnoreCase))
            {
                missing.Add($"{target.Source} {target.Path} # {target.Heading}");
            }
        }

        Assert.Equal([], missing);
    }

    [Fact]
    public void The_known_miss_query_has_its_two_terp_pages_as_targets()
    {
        var query = Assert.Single(GoldenSet.Queries, q => q.Query == "how to register an actor with backoff supervision");

        Assert.Equal(QueryCategory.CrossSource, query.Category);
        Assert.Equal([new GoldenTarget("terp", "/akka/backoff.md"), new GoldenTarget("terp", "/akka/actor-registration.md")], query.Targets);
    }
}
