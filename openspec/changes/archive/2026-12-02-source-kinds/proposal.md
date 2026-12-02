## Why

snotra only understands sites that publish `llms.txt`. The goal is larger: any documentation site, and in the end any website, should be usable as a lookup source. Two targets probed on 2026-12-02 show what is missing: getakka.net is a DocFX site with `toc.json` and no `llms.txt`, and learn.microsoft.com has neither but returns markdown for any page requested with `Accept: text/markdown` and is far too large to mirror. At the same time a review against akr found that snotra's structure is weaker than its sibling's in exactly the places a second kind of source would touch: three construction sites for the same object graph, a refresher that mixes HTTP with llms.txt specifics, a store that hard-codes llms.txt file names, and duplicated parsers.

## What Changes

- Introduce source kinds behind one interface, with the existing llms.txt handling as the first kind
- Add kind `docfx`: index from `toc.json`, pages from a markdown base URL (raw repository) that the project configures
- Add kind `negotiated`: pages fetched on demand with `Accept: text/markdown`, optional index from a `toc.json`, never mirrored
- Add kind `html`: index from `sitemap.xml` or a configured page list, pages converted from HTML to markdown; the fallback that makes any website usable
- Detect the kind by probing when `.snotra.json` does not name one
- `read_page` accepts a full URL for on-demand kinds; `search_docs` says when a source cannot be searched
- Restructure toward akr: one composition function per entry point, HTTP fetching split from "what to fetch", options class for cache root, freshness and parallelism, merged duplicate helpers, plain records in `Models/`, logic moved out of tool classes, in-memory section index for search
- **BREAKING** `.snotra.json` sources gain optional fields (`kind`, `markdown`, `index`, `pages`); existing files stay valid

## Capabilities

### New Capabilities
- `source-kinds`: The source interface, kind selection and probing, and what a source tells the tools it cannot do
- `docfx-source`: Mirroring a DocFX site from `toc.json` and a markdown base URL
- `negotiated-source`: On-demand pages through markdown content negotiation
- `html-source`: Generic websites through sitemap or page list and HTML to markdown conversion

### Modified Capabilities

## Impact

- `src/Snotra/Sources/` splits into `Sources/` (interface, registry, store, fetcher), `Sources/Kinds/` (one folder per kind), `Parsing/` and `Models/`
- `src/Snotra/Program.cs`, `Configuration/McpSetup.cs`: construction moves into shared composition functions
- `src/Snotra/Lookup/DocumentationLibrary.cs` and the three tools work against the interface
- New dependency candidate for HTML parsing, to be chosen in a spike with Native AOT as the deciding criterion
- README and `e2e/E2E-TEST-PLAN.md` gain the new kinds