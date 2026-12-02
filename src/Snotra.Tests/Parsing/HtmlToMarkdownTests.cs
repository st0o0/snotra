using Snotra.Parsing.Html;
using Snotra.Tests.Support;
using static VerifyXunit.Verifier;

namespace Snotra.Tests.Parsing;

public sealed class HtmlToMarkdownTests
{
    private static readonly Uri _page = new("https://site.example/docs/page.html");

    private static string Convert(string html) => HtmlToMarkdown.Convert(html, _page);

    private static string Page(string body, string title = "T") => $"<html><head><title>{title}</title></head><body>{body}</body></html>";

    [Fact]
    public void Main_is_converted_and_navigation_and_footer_are_left_out()
    {
        var markdown = Convert(Page("<nav>MENU</nav><main><h1>Title</h1><p>Text</p><pre><code>x = 1</code></pre></main><footer>FOOT</footer>"));

        Assert.Equal("# Title\n\nText\n\n```\nx = 1\n```\n", markdown);
    }

    [Fact]
    public void A_page_without_main_or_article_converts_the_body_without_scripts_and_styles()
    {
        var markdown = Convert(Page("<script>var a=1;</script><style>p{}</style><h1>H</h1><p>Body text</p>"));

        Assert.Equal("# H\n\nBody text\n", markdown);
    }

    [Fact]
    public void Article_is_used_when_there_is_no_main()
    {
        var markdown = Convert(Page("<div>outside</div><article><h1>In</h1><p>inside</p></article>"));

        Assert.DoesNotContain("outside", markdown, StringComparison.Ordinal);
        Assert.Contains("inside", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void The_document_title_becomes_the_first_heading_when_the_content_has_none()
    {
        var markdown = Convert(Page("<main><p>Only text</p></main>", "Page | Site"));

        Assert.Equal("# Page | Site\n\nOnly text\n", markdown);
    }

    [Fact]
    public void A_first_level_heading_in_the_content_keeps_the_title_out()
    {
        var markdown = Convert(Page("<main><h1>Own</h1></main>", "Other"));

        Assert.Equal("# Own\n", markdown);
    }

    [Fact]
    public void Hidden_elements_are_left_out()
    {
        var markdown = Convert(Page("<main><h1>H</h1><div hidden>a</div><div aria-hidden=\"true\">b</div><p>c</p><button>d</button></main>"));

        Assert.Equal("# H\n\nc\n", markdown);
    }

    [Fact]
    public void Nested_lists_and_ordered_lists_keep_their_structure()
    {
        var markdown = Convert(Page("<main><h1>H</h1><ul><li>one<ul><li>deep</li></ul></li><li>two</li></ul><ol start=\"3\"><li>x</li><li>y</li></ol></main>"));

        Assert.Equal("# H\n\n- one\n  - deep\n- two\n\n3. x\n4. y\n", markdown);
    }

    [Fact]
    public void Code_blocks_carry_the_language_from_the_code_the_pre_or_a_wrapper()
    {
        var markdown = Convert(Page(
            "<main><h1>H</h1><pre><code class=\"language-csharp\">a</code></pre><div class=\"language-sh\"><pre>b</pre></div><pre class=\"lang-js\">c</pre></main>"));

        Assert.Contains("```csharp\na\n```", markdown, StringComparison.Ordinal);
        Assert.Contains("```sh\nb\n```", markdown, StringComparison.Ordinal);
        Assert.Contains("```js\nc\n```", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void A_language_label_next_to_the_pre_is_dropped()
    {
        var markdown = Convert(Page("<main><h1>H</h1><div class=\"language-csharp\"><button class=\"copy\"></button><span class=\"lang\">csharp</span><pre><code>x</code></pre></div></main>"));

        Assert.Equal("# H\n\n```csharp\nx\n```\n", markdown);
    }

    [Fact]
    public void Inline_code_emphasis_quote_rule_and_break_are_written()
    {
        var markdown = Convert(Page("<main><h1>H</h1><p>Use <code>x</code>, <strong>bold</strong> and <em>it</em>.<br>Next</p><blockquote><p>q</p></blockquote><hr></main>"));

        Assert.Contains("Use `x`, **bold** and *it*.  \nNext", markdown, StringComparison.Ordinal);
        Assert.Contains("> q", markdown, StringComparison.Ordinal);
        Assert.Contains("\n---", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void Links_become_absolute_and_images_need_an_alt_text()
    {
        var markdown = Convert(Page("<main><h1>H</h1><p><a href=\"../a/b.html#x\">rel</a> <a href=\"/root\">root</a> <a href=\"#top\">skip</a> <img src=\"p.png\" alt=\"Pic\"><img src=\"q.png\"></p></main>"));

        Assert.Contains("[rel](https://site.example/a/b.html#x)", markdown, StringComparison.Ordinal);
        Assert.Contains("[root](https://site.example/root)", markdown, StringComparison.Ordinal);
        Assert.Contains("skip", markdown, StringComparison.Ordinal);
        Assert.DoesNotContain("#top", markdown, StringComparison.Ordinal);
        Assert.Contains("![Pic](https://site.example/docs/p.png)", markdown, StringComparison.Ordinal);
        Assert.DoesNotContain("q.png", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void A_closing_bracket_in_link_text_is_escaped()
    {
        var markdown = Convert(Page("<main><h1>H</h1><p><a href=\"/x\">list[0] and `y`</a></p></main>"));

        Assert.Contains("[list[0\\] and `y`](https://site.example/x)", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void Tables_become_pipe_tables_and_spanning_cells_keep_their_text()
    {
        var markdown = Convert(Page(
            "<main><h1>H</h1><table><tr><th colspan=\"2\">Wide</th><th>C</th></tr><tr><td rowspan=\"2\">a</td><td>b</td><td>c|d</td></tr><tr><td>e</td></tr></table></main>"));

        Assert.Contains("| Wide |  | C |\n| --- | --- | --- |\n| a | b | c\\|d |\n| e |  |  |", markdown, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("<div class=\"NOTE\"><h5>Note</h5><p>Body</p></div>", "**Note**\n\nBody")]
    [InlineData("<div class=\"alert alert-info\"><h5>Heads up</h5><p>Body</p></div>", "**Heads up**\n\nBody")]
    [InlineData("<div class=\"tip custom-block\"><p class=\"custom-block-title\">TIP</p><p>Body</p></div>", "**TIP**\n\nBody")]
    [InlineData("<details class=\"details custom-block\"><summary>More</summary><p>Body</p></details>", "**More**\n\nBody")]
    [InlineData("<div class=\"admonition\"><p>Body only</p></div>", "Body only")]
    public void Callouts_become_a_bold_title_line_followed_by_the_body(string html, string expected)
    {
        var markdown = Convert(Page($"<main><h1>H</h1>{html}</main>"));

        Assert.Equal($"# H\n\n{expected}\n", markdown);
    }

    [Fact]
    public void Chrome_that_generators_add_is_left_out()
    {
        var markdown = Convert(Page(
            "<main><h1>H</h1><a class=\"VPSkipLink\" href=\"#c\">Skip to content</a><ul class=\"breadcrumbs\"><li>Home</li></ul>"
            + "<h2>Sec<a class=\"header-anchor\" href=\"#sec\">#</a><span class=\"mw-editsection\">[edit]</span></h2>"
            + "<p>Fact<sup class=\"reference\">[1]</sup>.</p><div class=\"navbox\">NAV</div><div class=\"catlinks\">CAT</div><div id=\"toc\" class=\"toc\">TOC</div></main>"));

        Assert.Equal("# H\n\n## Sec\n\nFact.\n", markdown);
    }

    [Fact]
    public void Links_that_carry_a_common_class_name_are_not_removed()
    {
        var markdown = Convert(Page("<main><h1>H</h1><p><a class=\"reference internal\" href=\"/x\">kept</a></p></main>"));

        Assert.Contains("[kept](https://site.example/x)", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public void A_page_without_any_text_converts_to_nothing()
    {
        Assert.Equal(string.Empty, Convert("<html><body><script>x</script></body></html>"));
    }

    [Fact]
    public async Task Malformed_html_is_converted_to_readable_markdown() =>
        await Verify(Convert(SiteFixtures.ReadText("html", "pages/malformed.html")));

    [Fact]
    public async Task DocFX_article_excerpt() =>
        await Verify(HtmlToMarkdown.Convert(SiteFixtures.ReadText("html", "pages/docfx-article.html"), new Uri("https://getakka.net/articles/actors/receive-actor-api.html")));

    [Fact]
    public async Task VitePress_page() =>
        await Verify(HtmlToMarkdown.Convert(SiteFixtures.ReadText("html", "pages/vitepress-page.html"), new Uri("https://anvil.st0o0.net/csharp/coding-standards.html")));

    [Fact]
    public async Task Wikipedia_article_excerpt() =>
        await Verify(HtmlToMarkdown.Convert(SiteFixtures.ReadText("html", "pages/wikipedia-article.html"), new Uri("https://en.wikipedia.org/wiki/Actor_model")));
}
