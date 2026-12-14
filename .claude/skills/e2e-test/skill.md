---
name: e2e-test
description: Run end-to-end tests against all 3 snotra MCP tools with strict validation. Opus orchestrates, 2 Haiku subagents test in parallel. Results go to e2e/E2E-TEST-RESULTS-<date>.md.
---

# snotra E2E Test Skill

Run a full E2E test of all snotra MCP tools. Read `e2e/E2E-TEST-PLAN.md` for the complete
test plan with validation criteria.

## Important Rules

1. **No SKIP** — every check is PASS or FAIL. If a tool errors, it's FAIL.
2. **Never edit the test plan** during a run.
3. **Re-check FAILs** — before recording a FAIL from a Haiku subagent, re-run the tool
   yourself (Opus) to confirm. Only confirmed FAILs are recorded.
4. **Subagent results** — each Haiku returns ONLY a markdown table. Parse it, validate it.

## Execution Flow

### S0: Preflight

1. Load snotra MCP tools:

```
ToolSearch with query "+mcp__snotra"
```

If no `mcp__snotra__*` tools are found:

> **E2E test aborted.** snotra is not configured as an MCP server in this session.
>
> To configure: ensure `.mcp.json` contains `{"mcpServers":{"snotra":{"command":"snotra"}}}`
> and restart Claude Code.

Record S0.1 as PASS or FAIL.

2. Smoke test — call `list_pages()`:
   - PASS: result contains at least 1 source header (line starting with `#`) AND at least 1 page entry with path in parentheses
   - FAIL: abort the entire run, write results with only S0

Record S0.2 as PASS or FAIL. If FAIL, skip everything else and write report.

3. Extract dynamic context from the `list_pages()` result:
   - Parse the first source name from the first `# <name>` header (strip the page count in parentheses)
   - Parse the first page path from the first `- <title> (<path>)` entry
   - Extract a search keyword: take one meaningful word from the first page title (not "the", "a", "and", "of", "in", "to")
   - Call `read_page(source: "<first-source>", path: "<first-path>")` and extract the first `## <heading>` from the result

These values are injected into Haiku prompts as `<first-source>`, `<first-path>`, `<keyword>`, `<first-heading>`.

### S1–S2: Parallel Tool Checks

Launch exactly **2 Haiku agents in a single message** using the Agent tool:

#### Haiku #1: list_pages + search_docs

```
Agent({
  name: "e2e-list-search",
  model: "haiku",
  description: "E2E list_pages + search_docs checks",
  prompt: <see prompt template below>
})
```

**Haiku #1 Prompt:**

You are testing snotra MCP tools. For each check below, call the tool with the given input,
then validate the result against the criteria. Report results as a markdown table ONLY.

Format: `| # | Tool | Input | Expected | Status | Detail |`

The first loaded source is called "<first-source>". Use the keyword "<keyword>" for search checks.

Checks (read the test plan for full criteria):

- S1.1: `list_pages()` — PASS if contains at least 1 source header (`#`) AND at least 1 page entry with path in parentheses
- S1.2: `list_pages(source: "<first-source>")` — PASS if contains exactly 1 source header AND at least 1 page entry
- S1.3: `list_pages(source: "ZzzNonexistentSource999")` — PASS if contains "Unknown source" (case-insensitive)
- S1.4: `search_docs(query: "<keyword>")` — PASS if starts with "Found" AND contains at least 1 `[source] path` page block with at least 1 `- heading: excerpt` bullet and a `Read: read_page(...)` line
- S1.5: `search_docs(query: "<keyword>", source: "<first-source>")` — PASS if all `[source]` entries match "<first-source>"
- S1.6: `search_docs(query: "ZzzCompletelyNonexistentTopic999")` — PASS if contains "No section matches"
- S1.7: `search_docs(query: " -- ")` — PASS if contains "no searchable words" (case-insensitive)
- S1.8: `search_docs(query: "test", source: "ZzzNonexistentSource999")` — PASS if contains "Unknown source" (case-insensitive)
- S1.9: `search_docs(query: "<keyword>", limit: 2)` — PASS if at most 2 `- heading:` bullets in result

Return ONLY the markdown table. No other text.

#### Haiku #2: read_page

```
Agent({
  name: "e2e-read-page",
  model: "haiku",
  description: "E2E read_page checks",
  prompt: <see prompt template below>
})
```

**Haiku #2 Prompt:**

You are testing snotra MCP tools. For each check below, call the tool with the given input,
then validate the result against the criteria. Report results as a markdown table ONLY.

Format: `| # | Tool | Input | Expected | Status | Detail |`

The first loaded source is "<first-source>". Use path "<first-path>" and heading "<first-heading>" for checks.

Checks:

- S2.1: `read_page(source: "<first-source>", path: "<first-path>")` — PASS if contains markdown content (at least one `#` heading or paragraph), length > 50
- S2.2: `read_page(source: "<first-source>", path: "<first-path>", heading: "<first-heading>")` — PASS if contains the heading text AND result is non-empty
- S2.3: `read_page(source: "<first-source>", path: "/zzz-nonexistent-page.md")` — PASS if contains "No page" AND contains "Closest paths"
- S2.4: `read_page(source: "ZzzNonexistentSource999", path: "/anything.md")` — PASS if contains "Unknown source" (case-insensitive)
- S2.5: `read_page(source: "<first-source>", path: "<first-path>", heading: "ZzzNonexistentHeading999")` — PASS if contains "No section" AND lists headings

Return ONLY the markdown table. No other text.

### Result Validation

After both Haiku agents complete:

1. **Parse** each agent's markdown table
2. **Re-check FAILs**: For every FAIL row, call the tool yourself with the same input.
   If your result meets the criteria, record PASS. If it still fails, record FAIL.
3. Collect all results into the S1/S2 sections

### S3: Multi-Tool Scenarios (Opus sequential)

Run these yourself — do not delegate:

**S3.1 Search then read:**
1. Call `search_docs(query: "<keyword>")`
2. Parse first result: extract source, path, heading
3. Call `read_page(source: "<source>", path: "<path>", heading: "<heading>")`
4. PASS if Step 3 returns non-empty markdown content

**S3.2 List then read:**
1. Call `list_pages(source: "<first-source>")`
2. Parse first page entry: extract path
3. Call `read_page(source: "<first-source>", path: "<path>")`
4. PASS if Step 3 returns non-empty markdown content with at least one `#` heading

### Report Generation

Write results to `e2e/E2E-TEST-RESULTS-<YYYY-MM-DD>.md` using the format from the test
plan's S4 section. Include:

- Summary table with PASS/FAIL totals
- S0 preflight table
- S1 list_pages + search_docs table
- S2 read_page table
- S3 Multi-Tool Scenarios table

End with a one-line summary: "E2E complete: N/M passed."
