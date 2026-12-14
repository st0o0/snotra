using System.IO.Abstractions.TestingHelpers;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tests.Support;

namespace Snotra.Tests.Sources;

public sealed class SourceRegistryTests
{
    private const string TwoSources =
        """{ "sources": [ { "name": "anvil", "url": "https://anvil.example" }, { "name": "terp", "url": "https://terp.example/docs" } ] }""";

    private readonly MockFileSystem _fs = new();
    private readonly ListLogger<SourceRegistry> _logger = new();

    private SourceRegistry CreateRegistry() => new(_fs, _logger);

    private void GivenRepository(string projectFileJson)
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");
        _fs.Directory.CreateDirectory("C:/repo/src/App");
        _fs.File.WriteAllText("C:/repo/.snotra.json", projectFileJson);
    }

    [Fact]
    public void Load_in_nested_directory_finds_file_in_repository_root()
    {
        GivenRepository(TwoSources);

        var sources = CreateRegistry().Load("C:/repo/src/App");

        Assert.Equal(2, sources.Count);
        Assert.Equal(new SourceDefinition("anvil", new Uri("https://anvil.example")), sources[0]);
        Assert.Equal(new SourceDefinition("terp", new Uri("https://terp.example/docs")), sources[1]);
    }

    [Fact]
    public void Load_without_project_file_returns_empty_list_and_logs_nothing()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");
        _fs.Directory.CreateDirectory("C:/repo/src/App");

        var sources = CreateRegistry().Load("C:/repo/src/App");

        Assert.Empty(sources);
        Assert.Empty(_logger.Messages);
    }

    [Fact]
    public void Load_ignores_project_file_above_the_repository_root()
    {
        _fs.Directory.CreateDirectory("C:/outer");
        _fs.File.WriteAllText("C:/outer/.snotra.json", TwoSources);
        _fs.Directory.CreateDirectory("C:/outer/repo/.git");
        _fs.Directory.CreateDirectory("C:/outer/repo/src");

        var sources = CreateRegistry().Load("C:/outer/repo/src");

        Assert.Empty(sources);
    }

    [Fact]
    public void Load_treats_a_git_file_as_repository_root_marker()
    {
        _fs.Directory.CreateDirectory("C:/outer");
        _fs.File.WriteAllText("C:/outer/.snotra.json", TwoSources);
        _fs.Directory.CreateDirectory("C:/outer/worktree");
        _fs.File.WriteAllText("C:/outer/worktree/.git", "gitdir: elsewhere");
        _fs.Directory.CreateDirectory("C:/outer/worktree/src");

        var sources = CreateRegistry().Load("C:/outer/worktree/src");

        Assert.Empty(sources);
    }

    [Theory]
    [InlineData("""{ "name": "bad" }""")]
    [InlineData("""{ "name": "bad", "url": "docs/page" }""")]
    [InlineData("""{ "name": "bad", "url": "ftp://files.example" }""")]
    [InlineData("""{ "url": "https://nameless.example" }""")]
    public void Load_skips_invalid_entry_keeps_the_others_and_logs(string invalidEntry)
    {
        GivenRepository($$"""{ "sources": [ {{invalidEntry}}, { "name": "anvil", "url": "https://anvil.example" } ] }""");

        var sources = CreateRegistry().Load("C:/repo/src/App");

        var kept = Assert.Single(sources);
        Assert.Equal("anvil", kept.Name);
        var message = Assert.Single(_logger.Messages);
        Assert.StartsWith("Skipping source ", message);
    }

    [Fact]
    public void Load_keeps_first_entry_when_names_are_duplicated_and_logs()
    {
        GivenRepository("""{ "sources": [ { "name": "docs", "url": "https://first.example" }, { "name": "DOCS", "url": "https://second.example" } ] }""");

        var sources = CreateRegistry().Load("C:/repo/src/App");

        var kept = Assert.Single(sources);
        Assert.Equal(new Uri("https://first.example"), kept.Url);
        Assert.Equal("Skipping source DOCS: the name is already used by an earlier entry", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void Load_returns_empty_list_and_logs_when_the_project_file_is_not_valid_json()
    {
        GivenRepository("{ not json");

        var sources = CreateRegistry().Load("C:/repo/src/App");

        Assert.Empty(sources);
        Assert.StartsWith("Cannot read project file ", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void Load_accepts_comments_and_trailing_commas_in_the_project_file()
    {
        GivenRepository("""
            {
              // our docs
              "sources": [ { "name": "anvil", "url": "https://anvil.example", }, ],
            }
            """);

        var sources = CreateRegistry().Load("C:/repo/src/App");

        Assert.Equal("anvil", Assert.Single(sources).Name);
    }

    [Fact]
    public void Load_adds_argument_source_named_after_its_host()
    {
        GivenRepository("""{ "sources": [ { "name": "anvil", "url": "https://anvil.example" } ] }""");

        var sources = CreateRegistry().Load("C:/repo/src/App", ["https://terp.example/docs"]);

        Assert.Equal(2, sources.Count);
        Assert.Equal(new SourceDefinition("terp.example", new Uri("https://terp.example/docs")), sources[1]);
    }

    [Fact]
    public void Load_adds_argument_source_when_there_is_no_project_file()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");

        var sources = CreateRegistry().Load("C:/repo", ["https://terp.example"]);

        Assert.Equal("terp.example", Assert.Single(sources).Name);
    }

    [Theory]
    [InlineData("https://anvil.example")]
    [InlineData("https://anvil.example/")]
    public void Load_loads_an_argument_url_that_repeats_a_file_source_only_once(string argument)
    {
        GivenRepository("""{ "sources": [ { "name": "anvil", "url": "https://anvil.example" } ] }""");

        var sources = CreateRegistry().Load("C:/repo/src/App", [argument]);

        Assert.Equal("anvil", Assert.Single(sources).Name);
    }

    [Fact]
    public void Load_loads_a_repeated_argument_url_only_once()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");

        var sources = CreateRegistry().Load("C:/repo", ["https://terp.example", "https://terp.example/"]);

        Assert.Single(sources);
    }

    [Fact]
    public void Load_skips_an_argument_that_is_not_an_http_url_and_logs()
    {
        _fs.Directory.CreateDirectory("C:/repo/.git");

        var sources = CreateRegistry().Load("C:/repo", ["--verbose"]);

        Assert.Empty(sources);
        Assert.Equal("Skipping argument --verbose: it is not an absolute http or https URL", Assert.Single(_logger.Messages));
    }

    [Fact]
    public void Load_reads_kind_markdown_index_and_pages_of_an_entry()
    {
        GivenRepository(
            """
            { "sources": [ {
                "name": "akka", "url": "https://getakka.net", "kind": " DocFX ",
                "markdown": "https://raw.example/docs", "index": "https://getakka.net/toc.json",
                "pages": ["/a.html", " ", "/b.html"]
            } ] }
            """);

        var source = Assert.Single(CreateRegistry().Load("C:/repo"));

        Assert.Equal(SourceKind.Docfx, source.Kind);
        Assert.Equal(new Uri("https://raw.example/docs"), source.Markdown);
        Assert.Equal(new Uri("https://getakka.net/toc.json"), source.Index);
        Assert.Equal(["/a.html", "/b.html"], source.Pages);
    }

    [Fact]
    public void Load_of_an_entry_from_before_kinds_has_no_kind_and_works_as_before()
    {
        GivenRepository("""{ "sources": [ { "name": "anvil", "url": "https://anvil.example" } ] }""");

        var source = Assert.Single(CreateRegistry().Load("C:/repo"));

        Assert.Equal(new SourceDefinition("anvil", new Uri("https://anvil.example")), source);
        Assert.Null(source.Kind);
        Assert.Empty(_logger.Messages);
    }

    [Fact]
    public void Load_skips_an_entry_with_an_unknown_kind_loads_the_others_and_logs_it()
    {
        GivenRepository(
            """
            { "sources": [
                { "name": "odd", "url": "https://odd.example", "kind": "gopher" },
                { "name": "anvil", "url": "https://anvil.example" }
            ] }
            """);

        var sources = CreateRegistry().Load("C:/repo");

        Assert.Equal("anvil", Assert.Single(sources).Name);
        Assert.Contains("Skipping source odd: unknown kind 'gopher'", _logger.Messages);
    }

    [Theory]
    [InlineData("markdown")]
    [InlineData("index")]
    public void Load_skips_an_entry_whose_optional_url_is_not_absolute(string field)
    {
        GivenRepository($$"""{ "sources": [ { "name": "bad", "url": "https://bad.example", "{{field}}": "relative/path" } ] }""");

        Assert.Empty(CreateRegistry().Load("C:/repo"));
        Assert.Single(_logger.Messages);
    }

    [Fact]
    public void Load_trims_the_description()
    {
        GivenRepository("""{ "sources": [ { "name": "anvil", "url": "https://anvil.example", "description": "  Binding .NET conventions  " } ] }""");

        Assert.Equal("Binding .NET conventions", Assert.Single(CreateRegistry().Load("C:/repo")).Description);
    }

    [Fact]
    public void Load_treats_a_blank_description_as_none()
    {
        GivenRepository("""{ "sources": [ { "name": "anvil", "url": "https://anvil.example", "description": "   " } ] }""");

        Assert.Null(Assert.Single(CreateRegistry().Load("C:/repo")).Description);
    }

    [Fact]
    public void Load_gives_an_argument_source_no_description()
    {
        GivenRepository(TwoSources);

        var sources = CreateRegistry().Load("C:/repo", ["https://extra.example"]);

        Assert.Null(sources[^1].Description);
    }
}
