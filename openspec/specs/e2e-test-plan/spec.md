# e2e-test-plan Specification

## Purpose
TBD - created by archiving change e2e-test-skill. Update Purpose after archive.
## Requirements
### Requirement: Preflight checks validate tool availability

The test plan SHALL include a preflight section (S0) that verifies `mcp__snotra__*` tools are discoverable and that at least one documentation source is loaded.

#### Scenario: Tools are available and sources loaded

- **WHEN** ToolSearch finds `mcp__snotra__*` tools AND `list_pages()` returns at least 1 source
- **THEN** preflight PASS, extract source names for use in subsequent checks

#### Scenario: No snotra MCP tools found

- **WHEN** ToolSearch finds no `mcp__snotra__*` tools
- **THEN** preflight FAIL, abort entire run with setup instructions

#### Scenario: No sources loaded

- **WHEN** `list_pages()` returns "No sources are loaded"
- **THEN** preflight FAIL, abort with message to configure `.snotra.json`

### Requirement: list_pages checks cover happy and error paths

The test plan SHALL validate `list_pages` with no filter, with a valid source filter, and with an unknown source name.

#### Scenario: Unfiltered list

- **WHEN** `list_pages()` is called without arguments
- **THEN** result contains at least 1 source header (line starting with `#`) AND at least 1 page entry with path in parentheses

#### Scenario: Source-filtered list

- **WHEN** `list_pages(source: "<first-source>")` is called with a source name from preflight
- **THEN** result contains exactly 1 source header AND page entries

#### Scenario: Unknown source

- **WHEN** `list_pages(source: "ZzzNonexistentSource999")` is called
- **THEN** result contains "Unknown source" (case-insensitive)

### Requirement: search_docs checks cover matching, filtering, limits and errors

The test plan SHALL validate `search_docs` with keyword searches, source filters, limit parameter, and error conditions.

#### Scenario: Keyword search with results

- **WHEN** `search_docs(query: "<keyword>")` is called with a keyword that appears in loaded sources
- **THEN** result starts with "Found" AND contains at least 1 `[<source>]` entry with path and heading

#### Scenario: Source-filtered search

- **WHEN** `search_docs(query: "<keyword>", source: "<first-source>")` is called
- **THEN** all `[<source>]` entries in the result match the filtered source name

#### Scenario: No match

- **WHEN** `search_docs(query: "ZzzCompletelyNonexistentTopic999")` is called
- **THEN** result contains "No section matches"

#### Scenario: Empty query

- **WHEN** `search_docs(query: " -- ")` is called
- **THEN** result contains "no searchable words" (case-insensitive)

#### Scenario: Unknown source in search

- **WHEN** `search_docs(query: "test", source: "ZzzNonexistentSource999")` is called
- **THEN** result contains "Unknown source" (case-insensitive)

#### Scenario: Limit parameter

- **WHEN** `search_docs(query: "<keyword>", limit: 2)` is called
- **THEN** result contains at most 2 `[<source>]` entries

### Requirement: read_page checks cover reading, heading filter and errors

The test plan SHALL validate `read_page` for full page reads, heading-filtered reads, unknown pages, and unknown sources.

#### Scenario: Read a known page

- **WHEN** `read_page(source: "<source>", path: "<path>")` is called with a valid source and path from list_pages
- **THEN** result contains markdown content (at least one `#` heading or paragraph text)

#### Scenario: Read with heading filter

- **WHEN** `read_page(source: "<source>", path: "<path>", heading: "<heading>")` is called with a heading from search_docs
- **THEN** result contains the heading text AND is shorter than the full page

#### Scenario: Unknown page

- **WHEN** `read_page(source: "<source>", path: "/zzz-nonexistent-page.md")` is called
- **THEN** result contains "No page" AND suggests closest paths

#### Scenario: Unknown source in read

- **WHEN** `read_page(source: "ZzzNonexistentSource999", path: "/anything.md")` is called
- **THEN** result contains "Unknown source" (case-insensitive)

#### Scenario: Unknown heading

- **WHEN** `read_page(source: "<source>", path: "<path>", heading: "ZzzNonexistentHeading999")` is called
- **THEN** result contains "No section" AND lists available headings

### Requirement: Multi-tool scenarios validate end-to-end workflows

The test plan SHALL include cross-tool scenarios that chain tool calls to validate realistic agent workflows.

#### Scenario: Search then read

- **WHEN** `search_docs` returns a result with source, path and heading, THEN `read_page` is called with those values
- **THEN** `read_page` returns non-empty markdown content containing the heading text

#### Scenario: List then read

- **WHEN** `list_pages` returns a page entry with source and path, THEN `read_page` is called with those values
- **THEN** `read_page` returns non-empty markdown content

### Requirement: Results are written to a versioned report

Each E2E run SHALL write results to `e2e/E2E-TEST-RESULTS-<YYYY-MM-DD>.md` with a summary table (PASS/FAIL counts) and per-section tables.

#### Scenario: Report generation

- **WHEN** all checks complete
- **THEN** a report file exists at `e2e/E2E-TEST-RESULTS-<date>.md` with summary totals and all individual check results

