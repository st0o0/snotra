## Context

snotra has 3 MCP tools (`list_pages`, `search_docs`, `read_page`) tested with unit tests using `FakeDocSource` and `CachedLibrary`. There is no validation that the tools work from an agent's perspective against a running MCP server. AKR solved this with a Claude Code skill + markdown test plan — no C# test project, the agent itself drives the tools and writes a report. The pattern fits snotra: same packaging model, same MCP server shape.

The skill depends on whatever sources are loaded in the current session (via `.snotra.json`). It does not require specific sources — the checks validate tool behaviour (responses, error handling) against whatever is available.

## Goals / Non-Goals

**Goals:**

- Validate all 3 MCP tools work from an agent's perspective
- Catch regressions in tool registration, JSON serialization, AOT trimming
- Test happy paths, error paths (unknown source, no match, bad input), and multi-tool workflows
- Parallel execution via 2 Haiku subagents for speed
- Opus re-verification of any reported FAIL before recording
- Versioned markdown report per run

**Non-Goals:**

- Replacing existing unit tests
- Testing against specific documentation sites (tests are source-agnostic)
- Testing the refresh command (separate concern)
- Automated CI execution (this is a manual skill invocation)

## Decisions

### 2 Haiku agents instead of AKR's 4

AKR has 37 tools across 4 categories. snotra has 3 tools with ~20 checks total. Two agents provide enough parallelism without overhead:
- Haiku #1: `list_pages` + `search_docs` checks
- Haiku #2: `read_page` checks

Alternative: single agent — rejected because the checks are independent and parallelism halves wall-clock time.

### Source-agnostic checks

Checks validate tool *behaviour* (non-empty response, correct error message, expected format) rather than specific content. This avoids coupling the test plan to particular documentation sites.

Exception: S0.2 smoke test asserts that `list_pages` returns at least 1 source — if nothing is loaded, the entire run is meaningless.

### Same file structure as AKR

```
e2e/
  E2E-TEST-PLAN.md              # Validation criteria (never edited during a run)
  E2E-TEST-RESULTS-<date>.md    # One per run

.claude/skills/e2e-test/
  skill.md                      # Skill definition
```

Alternative: put the test plan inside the skill — rejected because the plan should be readable and reviewable independently.

### Preflight discovers source names dynamically

S0 calls `list_pages()` and extracts source names. These are passed to Haiku prompts so they can test source-filtered calls without hardcoding names.

## Risks / Trade-offs

- **[No sources loaded]** → Preflight aborts with clear message; the user must have a `.snotra.json` or pass URLs
- **[Haiku hallucination]** → Opus re-checks every FAIL before recording; false negatives are caught
- **[Test plan drift]** → Plan is versioned in repo; changes go through normal review
- **[Source content changes]** → Checks are behaviour-based, not content-based; a site update won't cause false failures

## Anvil pages

This change adds no C# code, only markdown files and a Claude Code skill definition. No Anvil coding conventions apply directly. The file structure follows the AKR precedent which aligns with the project structure conventions.
