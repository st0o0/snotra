using System.IO.Abstractions.TestingHelpers;
using Microsoft.Extensions.Time.Testing;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class RefreshCommandTests
{
    private readonly MockFileSystem _fs = new();
    private readonly StubHttpMessageHandler _handler = new();
    private readonly StringWriter _output = new();
    private readonly RefreshCommand _command;

    public RefreshCommandTests()
    {
        var store = new SourceStore(_fs, "C:/cache");
        var refresher = Refreshers.Create(new HttpClient(_handler), store, new FakeTimeProvider(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero)));
        _command = new RefreshCommand(new SourceRegistry(_fs), refresher, _output);
    }

    private void GivenRepositoryWithTwoSources()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");
        _fs.File.WriteAllText(
            "C:/repo/.snotra.json",
            """{ "sources": [ { "name": "rich", "url": "https://rich.example" }, { "name": "plain", "url": "https://plain.example" } ] }""");
    }

    [Fact]
    public async Task Run_prints_one_line_per_source_stating_fetched_unchanged_or_failed()
    {
        GivenRepositoryWithTwoSources();
        SiteFixtures.Serve(_handler, "rich", "https://rich.example");
        _handler.Unreachable("https://plain.example/llms.txt");

        var exitCode = await _command.RunAsync("C:/repo", TestContext.Current.CancellationToken);

        Assert.Equal(
            "rich: fetched (5 file(s) updated)\nplain: failed (connection refused)\n",
            _output.ToString().ReplaceLineEndings("\n"));
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public async Task Run_returns_zero_when_no_source_failed()
    {
        GivenRepositoryWithTwoSources();
        SiteFixtures.Serve(_handler, "rich", "https://rich.example");
        SiteFixtures.Serve(_handler, "plain", "https://plain.example");

        var exitCode = await _command.RunAsync("C:/repo", TestContext.Current.CancellationToken);

        Assert.Equal(0, exitCode);
        Assert.StartsWith("rich: fetched", _output.ToString());
    }

    [Fact]
    public async Task Run_without_sources_says_so_and_makes_no_request()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");

        var exitCode = await _command.RunAsync("C:/repo", TestContext.Current.CancellationToken);

        Assert.Equal(0, exitCode);
        Assert.Empty(_handler.Requests);
        Assert.Equal("no sources configured (add a .snotra.json to the repository)\n", _output.ToString().ReplaceLineEndings("\n"));
    }
}
