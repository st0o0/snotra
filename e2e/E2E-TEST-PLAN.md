# snotra E2E Test Plan

End-to-end validation of all 3 snotra MCP tools through realistic agent usage scenarios.
Invoked via `/e2e-test`. Opus orchestrates, 2 Haiku subagents test in parallel.

## S0: Preflight

### S0.1 Tool availability

- **Action**: ToolSearch for `mcp__snotra__*` tools
- **PASS**: At least 3 tools discovered (`list_pages`, `search_docs`, `read_page`)
- **FAIL**: Tools not available → abort with setup instructions

### S0.2 Smoke test

- **Action**: `list_pages()`
- **PASS**: Result contains at least 1 source header (line starting with `#`) AND at least 1 page entry with path in parentheses
- **FAIL**: Abort entire test run (no sources loaded)

### S0.3 Extract dynamic context

- **Action**: Parse `list_pages()` output from S0.2
- **Extract**: First source name, first page path, a keyword from a page title for search checks
- **Purpose**: Passed to Haiku prompts so checks use valid source/path values

---

## S1: list_pages + search_docs (Haiku #1)

### S1.1 list_pages — unfiltered

- **Action**: `list_pages()`
- **PASS**: Contains at least 1 source header (`#`) AND at least 1 page entry with path in parentheses

### S1.2 list_pages — source filter

- **Action**: `list_pages(source: "<first-source>")`
- **PASS**: Contains exactly 1 source header AND at least 1 page entry

### S1.3 list_pages — unknown source

- **Action**: `list_pages(source: "ZzzNonexistentSource999")`
- **PASS**: Contains "Unknown source" (case-insensitive)

### S1.4 search_docs — keyword search

- **Action**: `search_docs(query: "<keyword>")`
- **PASS**: Starts with "Found" AND contains at least 1 `[<source>] <path>` page block with at least 1 `- <heading>: <excerpt>` bullet and a `Read: read_page(...)` line

### S1.5 search_docs — source filter

- **Action**: `search_docs(query: "<keyword>", source: "<first-source>")`
- **PASS**: All `[<source>]` entries match the filtered source name

### S1.6 search_docs — no match

- **Action**: `search_docs(query: "ZzzCompletelyNonexistentTopic999")`
- **PASS**: Contains "No section matches"

### S1.7 search_docs — empty query

- **Action**: `search_docs(query: " -- ")`
- **PASS**: Contains "no searchable words" (case-insensitive)

### S1.8 search_docs — unknown source

- **Action**: `search_docs(query: "test", source: "ZzzNonexistentSource999")`
- **PASS**: Contains "Unknown source" (case-insensitive)

### S1.9 search_docs — limit parameter

- **Action**: `search_docs(query: "<keyword>", limit: 2)`
- **PASS**: Contains "Found 2 section(s)" or "Found 1 section(s)" (at most 2 `- <heading>:` bullets)

---

## S2: read_page (Haiku #2)

### S2.1 read_page — known page

- **Action**: `read_page(source: "<first-source>", path: "<first-path>")`
- **PASS**: Contains markdown content (at least one `#` heading or paragraph text), length > 50

### S2.2 read_page — heading filter

- **Action**: `read_page(source: "<first-source>", path: "<first-path>", heading: "<first-heading>")`
- **PASS**: Contains the heading text AND result is non-empty

### S2.3 read_page — unknown page

- **Action**: `read_page(source: "<first-source>", path: "/zzz-nonexistent-page.md")`
- **PASS**: Contains "No page" AND contains "Closest paths"

### S2.4 read_page — unknown source

- **Action**: `read_page(source: "ZzzNonexistentSource999", path: "/anything.md")`
- **PASS**: Contains "Unknown source" (case-insensitive)

### S2.5 read_page — unknown heading

- **Action**: `read_page(source: "<first-source>", path: "<first-path>", heading: "ZzzNonexistentHeading999")`
- **PASS**: Contains "No section" AND lists headings on the page

---

## S3: Multi-Tool Scenarios (Opus)

### S3.1 Search then read

1. `search_docs(query: "<keyword>")`
2. Parse first result: extract source, path, heading
3. `read_page(source: "<source>", path: "<path>", heading: "<heading>")`
- **PASS**: Step 3 returns non-empty markdown content

### S3.2 List then read

1. `list_pages(source: "<first-source>")`
2. Parse first page entry: extract path
3. `read_page(source: "<first-source>", path: "<path>")`
- **PASS**: Step 3 returns non-empty markdown content with at least one `#` heading

---

## S4: Results Format

### Report file

Write to: `e2e/E2E-TEST-RESULTS-<YYYY-MM-DD>.md`

### Report structure

```markdown
# snotra E2E Test Results — <YYYY-MM-DD>

## Summary

| Metric | Count |
|--------|-------|
| PASS   | N     |
| FAIL   | N     |
| Total  | N     |

## S0: Preflight

| # | Check | Status | Detail |
|---|-------|--------|--------|
| S0.1 | Tool availability | PASS/FAIL | ... |
| S0.2 | Smoke test | PASS/FAIL | ... |

## S1: list_pages + search_docs

| # | Tool | Input | Expected | Status | Detail |
|---|------|-------|----------|--------|--------|
| S1.1 | list_pages | (none) | source header + page entries | PASS/FAIL | ... |
...

## S2: read_page

| # | Tool | Input | Expected | Status | Detail |
|---|------|-------|----------|--------|--------|
| S2.1 | read_page | source + path | markdown content | PASS/FAIL | ... |
...

## S3: Multi-Tool Scenarios

| # | Scenario | Tools Used | Validation | Status | Detail |
|---|----------|------------|------------|--------|--------|
| S3.1 | Search then read | search_docs, read_page | Chain produces content | PASS/FAIL | ... |
| S3.2 | List then read | list_pages, read_page | Chain produces content | PASS/FAIL | ... |
```

### Rules

- **No SKIP**: Every check is PASS or FAIL
- **No editing the test plan during a run**
- **Re-check FAILs**: Opus re-runs any FAIL reported by a Haiku agent before recording it
