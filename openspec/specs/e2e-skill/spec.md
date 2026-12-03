# e2e-skill Specification

## Purpose
TBD - created by archiving change e2e-test-skill. Update Purpose after archive.
## Requirements
### Requirement: Skill is invocable as /e2e-test

The skill SHALL be defined at `.claude/skills/e2e-test/skill.md` and invocable via `/e2e-test` in Claude Code.

#### Scenario: Skill invocation

- **WHEN** user types `/e2e-test`
- **THEN** the E2E test run starts with preflight checks

### Requirement: Preflight aborts on failure

The skill SHALL abort the entire run if preflight checks fail, writing a partial report with only S0 results.

#### Scenario: Preflight failure aborts

- **WHEN** S0 preflight fails (no tools or no sources)
- **THEN** the run stops, a report is written with only S0 results, and the user sees an error message

### Requirement: Parallel Haiku execution

The skill SHALL launch exactly 2 Haiku subagents in a single Agent tool message for parallel execution.

#### Scenario: Two parallel agents

- **WHEN** preflight passes
- **THEN** Haiku #1 (list_pages + search_docs checks) and Haiku #2 (read_page checks) are launched in one message

### Requirement: Haiku agents receive dynamic source names

The skill SHALL pass source names discovered during preflight to each Haiku agent prompt so they can call tools with valid source parameters.

#### Scenario: Source names in prompts

- **WHEN** preflight extracts source names from `list_pages()` output
- **THEN** each Haiku prompt includes the first source name and a valid page path for use in source-filtered checks

### Requirement: Opus re-checks every FAIL

The skill SHALL re-run any tool call reported as FAIL by a Haiku agent before recording it in the final report.

#### Scenario: FAIL re-verification

- **WHEN** a Haiku agent reports a FAIL
- **THEN** Opus calls the same tool with the same input; if the result now meets criteria, the check is recorded as PASS

### Requirement: Multi-tool scenarios run on Opus

The skill SHALL execute multi-tool scenarios (S3) directly on Opus, not delegated to Haiku agents.

#### Scenario: Opus runs S3

- **WHEN** Haiku agents complete
- **THEN** Opus runs search→read and list→read chain scenarios sequentially

### Requirement: No SKIP status

Every check SHALL be recorded as PASS or FAIL. The skill SHALL NOT use SKIP as a status.

#### Scenario: No skips in report

- **WHEN** the report is written
- **THEN** every check row has status PASS or FAIL, never SKIP

### Requirement: Test plan is never edited during a run

The skill SHALL NOT modify `e2e/E2E-TEST-PLAN.md` during execution.

#### Scenario: Plan integrity

- **WHEN** the E2E test completes
- **THEN** `e2e/E2E-TEST-PLAN.md` is unchanged from before the run

