## Context

`search_docs` prints `[source] path - heading` plus an excerpt per section hit. `read_page` takes `heading` with several headings separated by `;` and matches each by plain text (`MarkdownSections.ExtractMany`). The server instructions are a fixed string in `McpSetup`. `SourceDefinition` has no description.

Anvil pages that apply: `/csharp/coding-standards/`, `/csharp/type-design/`, `/testing/philosophy/`, `/testing/assertions/`. Records are sealed and immutable, behaviour lives in small static pure functions, tests assert exact values and use Verify for the text output.

## Goals / Non-Goals

**Goals:**

- The agent learns what a source covers before its first query.
- A search result leads straight to one `read_page` call per page.

**Non-Goals:**

- Changing ranking, the limit (still counted in sections), the excerpt or the eval floors.
- Fetching descriptions from the sites.

## Decisions

### Description is optional data in `.snotra.json`

`SnotraProjectSource` and `SourceDefinition` get `string? Description`. The registry trims it; blank means none. Sources from command line URLs have none. The JSON context is source generated, so no reflection is added.

### Instructions are built by a pure function

`ServerInstructions.For(IReadOnlyList<SourceDefinition>)` returns the fixed text followed by one line per source (`- name: description` or `- name`). `McpSetup` computes it with `services.AddOptions<McpServerOptions>().Configure<ActiveSources>(...)`, so the sources are resolved from the container when the options are built and nothing is static.

### Grouping is separate from formatting

`PageGrouping.Group(IReadOnlyList<SectionHit>)` returns `PageHits(Source, Path, Sections)` in the order of each page's best hit, sections in rank order. `SearchDocsTools` only formats. Alternative: grouping inside `DocumentationLibrary.Search`; rejected because the eval and the limit semantics work on sections.

### The `Read:` hint

The hint joins the plain-text headings of all hit sections of the page with `; `. A section that is the page lead-in (no heading of its own) is marked by an optional `SectionHit.IsLeadIn` flag; it is listed as a bullet under the page title but left out of the hint. When a page only has lead-in hits, the hint has no `heading`. A heading that contains `;` cannot be named in a list, so it is left out of a multi-heading hint; a page with exactly one hit heading uses it as is, because `read_page` tries the whole argument as one heading first.

## Risks / Trade-offs

- [Long descriptions bloat the instructions] -> descriptions are one line by convention; documented in the README.
- [Hint headings with markup] -> `read_page` matches by plain text, so the heading as written is accepted.
