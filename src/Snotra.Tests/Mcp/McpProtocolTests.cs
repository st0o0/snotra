using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Snotra.Models;
using Snotra.Tests.Support;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Mcp;

public sealed partial class McpProtocolTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static FakeDocSource Docs() =>
        new FakeDocSource(
                new SourceDefinition("docs", new Uri("https://docs.example"), SourceKind.Negotiated, Description: "Test documentation."),
                SourceKind.Negotiated,
                searchable: true,
                hasIndex: true,
                [new PageEntry("Guide", "/guide.md", "First steps", null)])
            .WithPage("/guide.md", "# Guide\r\n\r\n## Buffers\r\n\r\nUse bounded buffers.\r\n\r\n## Other\r\n\r\nNothing here.\r\n");

    private static Task<McpTestServer> Start() => McpTestServer.StartAsync([Docs()], Ct);

    private static string TextOf(CallToolResult result) =>
        Assert.IsType<TextContentBlock>(Assert.Single(result.Content)).Text;

    [Fact]
    public async Task Initialize_names_the_server_with_the_package_version()
    {
        await using var server = await Start();

        Assert.Equal("Snotra", server.Client.ServerInfo!.Name);
        Assert.Equal(VersionInfo.Version, server.Client.ServerInfo.Version);
        Assert.Matches(PackageVersion(), server.Client.ServerInfo.Version);
    }

    [Fact]
    public async Task Initialize_carries_the_usage_text_and_the_loaded_sources()
    {
        await using var server = await Start();

        var instructions = server.Client.ServerInstructions;

        Assert.NotNull(instructions);
        Assert.StartsWith("snotra serves the project's documentation sites", instructions, StringComparison.Ordinal);
        Assert.EndsWith("Loaded sources:\n- docs: Test documentation.", instructions, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Tool_list_is_the_contract_an_agent_sees()
    {
        await using var server = await Start();

        var tools = await server.Client.ListToolsAsync(cancellationToken: Ct);

        var options = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions) { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        await Verify(JsonSerializer.Serialize(tools.Select(t => t.ProtocolTool).ToList(), options), "json");
    }

    [Fact]
    public async Task Tool_list_has_exactly_the_three_tools()
    {
        await using var server = await Start();

        var tools = await server.Client.ListToolsAsync(cancellationToken: Ct);

        Assert.Equal(["list_pages", "search_docs", "read_page"], tools.Select(t => t.Name));
    }

    [Fact]
    public async Task List_pages_call_returns_the_pages_of_the_source()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync("list_pages", new Dictionary<string, object?> { ["source"] = "docs" }, cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.Equal("# docs (1 pages)\nTest documentation.\n- Guide (/guide.md): First steps", TextOf(result));
    }

    [Fact]
    public async Task Search_docs_call_returns_the_hit_section_and_a_read_call()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync("search_docs", new Dictionary<string, object?> { ["query"] = "buffers" }, cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.Equal(
            "Found 1 section(s) on 1 page(s) for 'buffers':\n\n[docs] /guide.md\n- Buffers: Use bounded buffers.\nRead: read_page(source: \"docs\", path: \"/guide.md\", heading: \"Buffers\")",
            TextOf(result));
    }

    [Fact]
    public async Task Read_page_call_returns_the_section()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync(
            "read_page",
            new Dictionary<string, object?> { ["source"] = "docs", ["path"] = "/guide.md", ["heading"] = "Buffers" },
            cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.Equal("## Buffers\n\nUse bounded buffers.", TextOf(result));
    }

    [Fact]
    public async Task A_missing_required_argument_is_named()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync("search_docs", new Dictionary<string, object?>(), cancellationToken: Ct);

        Assert.True(result.IsError);
        Assert.Equal("search_docs needs the argument 'query'.", TextOf(result));
    }

    [Fact]
    public async Task Every_missing_required_argument_is_named()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync("read_page", new Dictionary<string, object?> { ["heading"] = "Buffers" }, cancellationToken: Ct);

        Assert.True(result.IsError);
        Assert.Equal("read_page needs the arguments 'source', 'path'.", TextOf(result));
    }

    [Fact]
    public async Task A_tool_without_required_arguments_runs_without_arguments()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync("list_pages", cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.StartsWith("# docs (1 pages)", TextOf(result), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_unknown_tool_is_a_protocol_error()
    {
        await using var server = await Start();

        var error = await Assert.ThrowsAsync<McpProtocolException>(async () =>
            await server.Client.CallToolAsync("nope", new Dictionary<string, object?>(), cancellationToken: Ct));

        Assert.Equal(McpErrorCode.InvalidParams, error.ErrorCode);
        Assert.Contains("Unknown tool: 'nope'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_limit_passed_as_a_string_is_accepted()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync(
            "search_docs",
            new Dictionary<string, object?> { ["query"] = "buffers", ["limit"] = "2" },
            cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.StartsWith("Found 1 section(s) on 1 page(s) for 'buffers':", TextOf(result), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_unknown_source_names_the_loaded_sources()
    {
        await using var server = await Start();

        var result = await server.Client.CallToolAsync(
            "search_docs",
            new Dictionary<string, object?> { ["query"] = "buffers", ["source"] = "nope" },
            cancellationToken: Ct);

        Assert.False(result.IsError ?? false);
        Assert.Equal("Unknown source 'nope'. Loaded sources: docs.", TextOf(result));
    }

    [Fact]
    public async Task No_tool_output_contains_a_carriage_return()
    {
        await using var server = await Start();

        var calls = new (string Tool, Dictionary<string, object?> Arguments)[]
        {
            ("list_pages", []),
            ("search_docs", new() { ["query"] = "buffers" }),
            ("search_docs", new() { ["query"] = "zzzz" }),
            ("read_page", new() { ["source"] = "docs", ["path"] = "/guide.md" }),
            ("read_page", new() { ["source"] = "docs", ["path"] = "/guide.md", ["heading"] = "Buffers; Missing" }),
            ("read_page", new() { ["source"] = "docs", ["path"] = "/missing.md" }),
            ("read_page", new() { ["source"] = "nope", ["path"] = "/guide.md" }),
        };

        foreach (var (tool, arguments) in calls)
        {
            var result = await server.Client.CallToolAsync(tool, arguments, cancellationToken: Ct);

            Assert.DoesNotContain('\r', TextOf(result));
        }
    }

    [GeneratedRegex(@"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$")]
    private static partial Regex PackageVersion();
}
