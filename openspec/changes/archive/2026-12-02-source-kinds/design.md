## Context

Review of snotra against akr (2026-12-02), verdict per aspect: composition root worse (three construction sites: `McpSetup`, `Program.RunRefreshAsync`, `HookRunner`), options worse (static `CacheLocation`, constants in `SourceRefresher`), layering worse (`Sources/` mixes fetch, storage, config, parsers and records), fetch and cache split worse (`SourceRefresher` does HTTP and writes while `SourceStore` owns the paths), file system access equal, tools equal, logging equal, tests slightly better. Duplicates found: two llms.txt link parsers (`IndexLink.cs`, `LlmsPageIndex.cs`), fence and heading helpers in `PageExtractor` and `MarkdownSections`, atomic write only in the refresher.

Probes (2026-12-02):
- getakka.net: `/toc.json` and `/articles/toc.json` exist (DocFX; items with `name`, `href` ending in `.html`, nested `items`). The markdown sources are reachable at `https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs/<path>.md` and start with a YAML front matter block.
- learn.microsoft.com: any page returns `text/markdown` with front matter when asked with `Accept: text/markdown`. A docset index exists as `toc.json` (for example `/en-us/dotnet/fundamentals/toc.json`, items with `href` and `toc_title`, nested `children`). A search endpoint exists at `/api/search`, with a response shape specific to that site.

Already generic and untouched in behaviour: `SourceDefinition`, `SourceRegistry`, `MarkdownSections`, `SectionSearch`, `PageText.Clean`.

## Goals / Non-Goals

**Goals:**
- A second, third and fourth kind of source without any site being special in code
- snotra's structure reaches akr's: one place per responsibility, thin entry points

**Non-Goals:**
- Sites that need a login, JavaScript rendering or a headless browser
- Site-specific search APIs (Learn's `/api/search`): an on-demand source is not searchable in this change
- Crawling by following links

## Decisions

### One interface, created through a registry keyed by kind
```csharp
public interface IDocSource
{
    SourceDefinition Definition { get; }
    string Kind { get; }
    bool IsSearchable { get; }                              // search runs over ListPages + ReadCachedPage
    bool HasIndex { get; }                                  // false: pages are read by path or URL only
    IReadOnlyList<PageEntry>? ListPages();                  // cache only; null when nothing is cached
    string? ReadCachedPage(string path);                    // cache only
    Task<string?> ReadPageAsync(string path, CancellationToken cancellationToken);   // may fetch
    Task<SourceRefreshResult> RefreshAsync(CancellationToken cancellationToken);     // no-op for on-demand kinds
}

public interface IDocSourceKind { string Name { get; } IDocSource Create(SourceDefinition source); }
```
`DocSourceFactory(IEnumerable<IDocSourceKind>, SourceStore)` resolves the kind of a source (`kind` of the project file, else the one stored in `meta.json`, else `llms` for caches from before kinds) and creates it; a known kind without implementation yields a source whose refresh fails with "kind X is not supported yet". Kinds are registered explicitly in `AddSnotraCore` (`services.AddSingleton<IDocSourceKind, XSourceKind>()`), no reflection. Search stays in `DocumentationLibrary` and runs over `ListPages` plus `ReadCachedPage` for searchable kinds, so no kind implements scoring. The interface is public because `DocumentationLibrary` and the tools are. Alternative considered: separate interfaces for mirror and on-demand sources. Rejected, every caller would branch on the type.

### Probing is the first kind's refresh plus three requests
Without a named or stored kind, `SourceRefresher` runs the refresh of the `llms` kind: a site with `llms.txt` is mirrored with no extra request and `Kind` is stored in `meta.json`. A 404 for `llms.txt` (a network error is reported as is) continues with `KindProber`: `toc.json` with a DocFX shape, then `Accept: text/markdown` on the base URL answering `text/markdown`, then `sitemap.xml` with `<urlset>` or `<sitemapindex>`. A found kind that is registered is stored; one that is not yet implemented fails with "kind X is not supported yet" and is not stored. When every probe fails the reason lists each attempt.

### Kinds are protocols, not sites
| Kind | Index | Pages | Mirrored | Searchable |
|------|-------|-------|----------|------------|
| `llms` | `llms.txt` | per-page `.md`, else `llms-full.txt` | yes | yes |
| `docfx` | `toc.json`, following nested `tocHref` | `<markdown base>/<href with .md>` | yes | yes |
| `negotiated` | optional `toc.json` named in `index` | page URL with `Accept: text/markdown`, cached after first read | no | no |
| `html` | `sitemap.xml`, or `pages` listed in the project file | page URL, HTML converted to markdown | yes, capped | yes |

getakka.net is a `docfx` source with a markdown base; learn.microsoft.com is a `negotiated` source. Nothing in the code knows either name.

### `.snotra.json` grows optional fields
```json
{ "sources": [
  { "name": "anvil", "url": "https://anvil.st0o0.net" },
  { "name": "akka", "url": "https://getakka.net", "kind": "docfx", "markdown": "https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs" },
  { "name": "dotnet", "url": "https://learn.microsoft.com/en-us/dotnet", "kind": "negotiated", "index": "https://learn.microsoft.com/en-us/dotnet/fundamentals/toc.json" }
] }
```
Without `kind`, refresh probes in this order and stores the result in the source metadata: `llms.txt`, `toc.json`, markdown negotiation on the base URL, `sitemap.xml`. A `docfx` source without `markdown` falls back to HTML conversion of its pages.

### On-demand pages are cached after the first read
`ReadPageAsync` of a `negotiated` source fetches with the stored ETag and writes the page to the cache like any other. The page is then available to `ReadCachedPage`. `read_page` accepts a full URL inside the source's base URL as the path. `list_pages` shows the optional index, or says that the source has no index and pages are read by URL.

### HTML conversion is chosen by a spike, with Native AOT as the gate
Candidates: AngleSharp, HtmlAgilityPack with a small converter, or a hand-written tolerant tokenizer limited to headings, paragraphs, lists, code, tables and links. The spike publishes each with ILC and converts three real pages (a DocFX page, a VitePress page, a plain article). The first candidate with zero trim and AOT warnings and readable output wins. Content is taken from `<main>`, else `<article>`, else `<body>`, with `nav`, `header`, `footer`, `aside`, `script` and `style` removed. The `html` kind mirrors at most a configured number of pages (default 200) and says so when the site has more.

### Structure follows akr: one composition function per entry point
`SnotraServices.AddSnotraCore(IServiceCollection)` registers what every mode needs (file system, time, options, registry, store). The server and `refresh` are two modes composed from the same host builder and that function; each adds a Terp setup on top: the server adds MCP and the refresh hosted service (`AddSnotraFetching`), `refresh` adds the HTTP side. `Program.cs` only picks the mode, builds, runs that mode's command and returns the exit code.

### Fetching is one class, "what to fetch" is the kind
`ConditionalFetcher` owns HTTP, ETags, the freshness window and atomic writes through `SourceStore`. Each kind lists what it needs and how a response becomes a cached file. `SourceStore` becomes a pure path and disk layer with no file names of any kind in it.

### `SnotraOptions` replaces `CacheLocation` and the constants
Cache root (`SNOTRA_HOME`), freshness window, page parallelism and the HTML page cap, bound from the environment the way `AkrOptions` does it.

### Folders
`Models/` for plain records, `Parsing/` for markdown and index parsers (one llms.txt parser, one set of fence and heading helpers), `Sources/` for interface, registry, store and fetcher, `Sources/Kinds/<Kind>/` per kind, `Lookup/` for library, search and path suggestions, `Tools/` thin.

## Risks / Trade-offs

- [HTML conversion quality varies by site] → the `html` kind is the fallback, not the default; probing prefers the three structured kinds; the cap keeps a bad site cheap
- [No AOT-clean HTML parser] → the hand-written tokenizer is the fallback candidate; if none passes, the `html` kind ships in a follow-up change
- [The restructuring touches most files] → behaviour is pinned first: the 188 tests and the snapshot outputs must stay green and unchanged through the refactoring tasks
- [Probing costs requests on first refresh] → at most four small requests per source, result stored
- [On-demand sources cannot be searched] → stated in tool output and README

## Migration Plan

1. Refactor with unchanged behaviour (tasks 1 to 4), tests and snapshots untouched.
2. Add kinds one at a time, each with fixtures and tests.
3. Update README and the end-to-end plan; rerun the plan including getakka.net and learn.microsoft.com.

## Open Questions

- Is delegated search for on-demand sources worth a per-site adapter later, or is the `microsoft-docs` MCP server enough for Learn?

## Implementation notes (sections 5 and 6)

- `IDocSource.ReadPageAsync` returns `PageRead(Text, Problem)` instead of `string?`, so an on-demand fetch that failed (404, server answered HTML) can say why; the tools print the problem.
- `docfx`: pages are listed with the toc hierarchy joined by " / " as section. Nested tocs follow `tocHref` and items whose `href` is a `toc.*` file, once each (cycle guard), at most 8 tocs deep and 16 items deep. Items carrying a `type` property are DocFX-generated API reference without markdown source and are not listed (the API toc of a large site has thousands). A page that a parent entry lists without a section is listed once under the section a toc gives it. Page paths are the site paths (`/articles/x.html`); `.html` and `.md` are both accepted when reading. Markdown goes through `PageText.Clean` and then `DocfxMarkdown.Convert` (alerts to bold label, code and file includes to a one-line reference, xrefs to the uid or link text).
- `negotiated`: each page is cached as `pages/<path>.md` (`index.md` for a trailing slash) so a page and the pages below it never collide. The optional index is cached as `index.json`. A failed refetch serves the cached copy.
- `read_page` URL handling lives in `DocumentationLibrary.Locate`: a full URL is matched on path segments against every loaded source, the longest base wins and the `source` argument is ignored for URLs; no match returns a message without any request.
- Shared mirroring code (`Mirror`, `PageFetch`, `FetchOptions`) is used by all three kinds; `ConditionalFetcher` gained Accept and required-media-type support.
- `SourceRefreshService` invalidates the library when the resolved kind of a source changed during the refresh, in addition to `Fetched`.

## HTML conversion spike (task 7.1) and implementation notes (section 7)

Spike outcome: **AngleSharp 1.11.0 as parser plus an own DOM to markdown walker.** Each candidate was published with ILC and run over a DocFX page, a VitePress page, a Wikipedia article and a deliberately malformed file. AngleSharp, HtmlAgilityPack and a hand-written tokenizer produced zero trim and AOT warnings at the ILC compile step; ReverseMarkdown failed on readability (layout tables, unbalanced emphasis). AngleSharp was chosen because it follows the HTML5 parsing algorithm, so broken markup (unclosed paragraphs, stray end tags, unknown entities) is repaired the way a browser repairs it. No native binary could be linked on the spike machine (no C++ build tools), so AOT runtime behaviour is unverified until CI.

- `Parsing/Html/`: `HtmlTree` is the only type that knows AngleSharp; it builds the small `HtmlNode` DOM. `HtmlToMarkdown` picks the content root (`main`, else `article`, else `body`; a root without text falls through to the next), `HtmlWalker` writes blocks, `HtmlInline` inline content and links, `HtmlTable` pipe tables (colspan pads the covered columns, rowspan keeps the text), `CodeLanguage` finds the language label. Document title becomes the first heading only when the content has no h1; the full title is kept, nothing is guessed about a site suffix.
- Generic noise lives as data in `HtmlNoise`: removed tags and ARIA roles, class names of page chrome (skip links, breadcrumbs, tables of contents, edit links, heading anchors, reference markers, navboxes, category lists, code language labels; some only on a given tag so `a.reference` of other generators stays) and callout class names. A callout (`alert`, `admonition`, `custom-block`, `callout`, or `note`/`tip`/`warning` with a title element) is written as a bold title line followed by its body.
- The transform step: `FetchOptions.Transform` turns the decoded response body into the text that is cached; `ConditionalFetcher` writes whatever the transform returns. ETag and freshness work on the server's response, so a 304 keeps the converted copy. `FetchOptions.RequiredMediaTypes` replaced the single required type (html accepts `text/html` and `application/xhtml+xml`); a wrong type is flagged on `FileSync` so the refresh result can count it.
- The `html` kind: index from the `pages` list (paths or URLs inside the base), else `sitemap.xml`, one level of `<sitemapindex>`, else the `Sitemap:` lines of robots.txt when `/sitemap.xml` is missing. Sitemaps and robots.txt are cached and revalidated like pages. Pages inside the base are canonicalised (`HtmlPagePaths`), robots.txt rules for `snotra` (else `*`) are applied by longest prefix, then the list is cut at `SNOTRA_HTML_PAGE_LIMIT` (default 200). The refresh result names how many pages were left out, skipped by robots.txt, and skipped as not HTML. `ListPages` lists the pages that are cached, titled by the converted h1.
- `docfx` without a `markdown` base (task 7.0) mirrors its toc pages through the same `HtmlMirror` (robots.txt, limit, conversion) and caches them as `pages/<path>.md`; the DocFX markdown cleanup is skipped for them. `UnsupportedKindSource` was removed; a kind name this build does not register reads as `llms`.
- Known weak spots of the converter: no escaping of markdown characters in plain text, reference lists and bibliographies of articles are kept, layout tables become pipe tables, pages that only render through JavaScript convert to their title.
