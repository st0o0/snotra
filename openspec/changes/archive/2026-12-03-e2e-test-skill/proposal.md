## Why

snotra has unit tests with fakes but no validation that the MCP tools work end-to-end from an agent's perspective. AKR solved this with a Claude Code skill that orchestrates Haiku subagents against the live MCP server — no test project, no compilation, just real tool calls with strict pass/fail criteria. snotra should have the same pattern to catch regressions in tool registration, serialization, and AOT trimming.

## What Changes

- Add `e2e/E2E-TEST-PLAN.md` — the full test plan with validation criteria for all 3 MCP tools (`list_pages`, `search_docs`, `read_page`)
- Add `.claude/skills/e2e-test/skill.md` — Claude Code skill that orchestrates the E2E run (preflight, 2 parallel Haiku agents, Opus re-check of FAILs, multi-tool scenarios, report generation)
- Add `e2e/` directory for test results (each run writes `E2E-TEST-RESULTS-<date>.md`)

## Capabilities

### New Capabilities

- `e2e-test-plan`: Test plan with validation criteria for all snotra MCP tools
- `e2e-skill`: Claude Code skill that orchestrates E2E test execution

### Modified Capabilities

(none)

## Impact

- New files only: `e2e/E2E-TEST-PLAN.md`, `.claude/skills/e2e-test/skill.md`
- No code changes, no new dependencies
- Invoked manually via `/e2e-test`
