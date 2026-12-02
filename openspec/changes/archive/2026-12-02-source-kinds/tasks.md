## 1. Pin behaviour

- [x] 1.1 Confirm all tests and Verify snapshots are green and committed; no snapshot may change in sections 2 to 4

## 2. Structure: composition and options

- [x] 2.1 Add `SnotraOptions` (cache root, freshness, parallelism) bound from the environment; remove `CacheLocation` and the constants in the refresher
- [x] 2.2 Add `SnotraServices.AddSnotraCore` and use it from `McpSetup` and from `refresh`
- [x] 2.3 Compose the hook through the same builder and `AddSnotraCore` as an offline profile (no fetcher, refresher or hosted service, nothing started, fails open); `HookRunner` receives its collaborators by injection
- [x] 2.4 Split `HookRunner` into input reading, start composition and gate evaluation
- [x] 2.5 Reduce `Program.cs` to dispatch

## 3. Structure: fetching, parsing, folders

- [x] 3.1 Extract `ConditionalFetcher`; move atomic write into `SourceStore`; make `DeliveryState` use it
- [x] 3.2 Merge the two llms.txt link parsers into one; merge the fence and heading helpers
- [x] 3.3 Move plain records to `Models/` and parsers to `Parsing/`; one type per file
- [x] 3.4 Move path suggestions and source selection out of the tool classes into `Lookup/`
- [x] 3.5 Add an in-memory section index so search does not re-read every page per call

## 4. Source kinds seam

- [x] 4.1 Add `IDocSource` and the `llms` kind as its first implementation, behaviour unchanged
- [x] 4.2 `DocumentationLibrary` and the tools work against the interface
- [x] 4.4 Extend `.snotra.json` with `kind`, `markdown`, `index`, `pages`; old files stay valid
- [x] 4.5 Kind probing on refresh, result stored in the source metadata
- [x] 4.6 Scope change 2026-12-02: remove hook mode and rule manifests (`Hook/`, `Rules/`, `llms-rules.json`, delivery state); snotra is a pure lookup tool

## 5. Kind docfx

- [x] 5.1 Fixtures from getakka.net: `toc.json`, a nested toc, three pages
- [x] 5.2 Parse `toc.json` including nested `tocHref` into pages with sections
- [x] 5.3 Mirror pages from the markdown base URL; strip front matter
- [x] 5.4 Tests for every scenario in the spec

## 6. Kind negotiated

- [x] 6.1 Fixtures from learn.microsoft.com: one page as markdown, one `toc.json`
- [x] 6.2 `ReadPageAsync` with `Accept: text/markdown`, ETag and cache write
- [x] 6.3 Optional index from `toc.json` (`toc_title`, `href`, `children`)
- [x] 6.4 `read_page` accepts a URL inside the source; `search_docs` and `list_pages` report what the kind cannot do
- [x] 6.5 Tests for every scenario in the spec

## 7. Kind html

- [x] 7.0 Wire the docfx fallback: a `docfx` source without `markdown` fails its refresh with "docfx without a markdown base needs the html kind, which is not supported yet" (`DocfxSource.NeedsHtmlKind`); replace that with page fetching and conversion through the html kind (page list from `toc.json`, the same `Mirror`, `FetchOptions`, `PageFetch` seam)
- [x] 7.1 Spike: three HTML to markdown candidates against Native AOT and three real pages; record the choice in `design.md`
- [x] 7.2 Sitemap and page list as index, with the page cap
- [x] 7.3 Content extraction and conversion
- [x] 7.4 Tests for every scenario in the spec

## 8. Proof

- [x] 8.1 README: kinds table, `.snotra.json` fields, limits per kind
- [x] 8.2 End-to-end plan: add getakka.net (`docfx`), learn.microsoft.com (`negotiated`) and one plain website (`html`); run it
- [x] 8.3 `dotnet format --verify-no-changes`, Slopwatch clean, all tests green