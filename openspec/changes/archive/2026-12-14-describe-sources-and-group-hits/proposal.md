## Why

A benchmark with LLM subjects showed that agents often start with the wrong vocabulary because they do not know what each source covers: 11 of 12 runs searched at least twice. Hits of one page are also printed as separate entries, so agents search again or answer from excerpts instead of reading, although `read_page` already accepts several headings in one call.

## What Changes

- A source entry in `.snotra.json` may carry an optional one-line `description`.
- `list_pages` prints the description under the source header.
- The MCP server instructions list the loaded sources with their descriptions, so an agent can choose the `source` argument and its vocabulary.
- The repo's own `.snotra.json` describes its three sources.
- `search_docs` prints one block per page: the hit sections as bullets and a ready-to-copy `read_page` call with all hit headings joined by `; `.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `source-registry`: a source entry may carry a `description`.
- `lookup-tools`: `list_pages` shows the description, the server instructions list the sources, `search_docs` groups hits by page and names the `read_page` call.

## Impact

- `SnotraProjectSource`, `SourceDefinition`, `SourceRegistry`, `McpSetup`, `ListPagesTools`, `SearchDocsTools`, new `PageHits` model and `PageGrouping`, new `ServerInstructions` text builder.
- `SectionHit` gains an optional `IsLeadIn` flag.
- `README.md`, `.snotra.json`, e2e plan and skill assertions on the old output format.
- Ranking, limit semantics and the retrieval eval do not change.
