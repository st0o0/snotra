using Snotra.Lookup;
using Snotra.Models;
using Snotra.Tests.Support;

namespace Snotra.Tests.Eval;

public sealed class ScriptedAgentTests
{
    [Fact]
    public void The_agent_limits_are_five_sections_and_two_pages()
    {
        Assert.Equal(5, ScriptedAgent.SearchLimit);
        Assert.Equal(2, ScriptedAgent.PagesRead);
    }

    [Fact]
    public async Task The_agent_reads_the_hit_sections_of_the_first_two_pages_as_the_read_line_names_them()
    {
        var agent = new ScriptedAgent(Library(3));

        var run = await agent.RunAsync("needle", TestContext.Current.CancellationToken);

        Assert.Equal(3, run.Calls);
        Assert.Equal([new AgentReadCall("docs", "/p1.md", "Hit"), new AgentReadCall("docs", "/p2.md", "Hit")], run.Reads);
        Assert.Contains("hit-body-1", run.Text, StringComparison.Ordinal);
        Assert.Contains("hit-body-2", run.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("miss-body-1", run.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("miss-body-2", run.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task One_page_of_hits_costs_two_calls()
    {
        var agent = new ScriptedAgent(Library(1));

        var run = await agent.RunAsync("needle", TestContext.Current.CancellationToken);

        Assert.Equal(2, run.Calls);
        Assert.Equal([new AgentReadCall("docs", "/p1.md", "Hit")], run.Reads);
    }

    [Fact]
    public async Task A_query_without_hits_costs_one_call()
    {
        var agent = new ScriptedAgent(Library(2));

        var run = await agent.RunAsync("absent", TestContext.Current.CancellationToken);

        Assert.Equal(1, run.Calls);
        Assert.Equal([], run.Reads);
    }

    [Fact]
    public void A_fact_is_found_across_line_breaks_and_with_exact_case()
    {
        Assert.True(FactText.Contains("the  default\r\nis `0.2`", "default is `0.2`"));
        Assert.False(FactText.Contains("the default is `0.2`", "Default"));
    }

    [Fact]
    public void Line_endings_count_as_one_character()
    {
        Assert.Equal(5, FactText.Length("a\r\nb\r\nc"));
    }

    private static DocumentationLibrary Library(int pages)
    {
        var entries = Enumerable.Range(1, pages).Select(i => new PageEntry($"P{i}", $"/p{i}.md", null, null)).ToList();
        var source = new FakeDocSource(FakeLibrary.Definition("docs"), SourceKind.Negotiated, searchable: true, hasIndex: true, entries);
        for (var i = 1; i <= pages; i++)
        {
            // Earlier pages repeat the term more often, so they rank higher.
            source.WithPage($"/p{i}.md", $"# P{i}\n\nintro {i}\n\n## Hit\n\nhit-body-{i} {string.Concat(Enumerable.Repeat("needle ", pages - i + 1))}\n\n## Miss\n\nmiss-body-{i}\n");
        }

        return FakeLibrary.Build(source);
    }
}
