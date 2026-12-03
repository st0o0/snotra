## 1. Test plan

- [x] 1.1 Create `e2e/E2E-TEST-PLAN.md` with all check definitions: S0 preflight (2 checks), S1 list_pages + search_docs (9 checks), S2 read_page (5 checks), S3 multi-tool scenarios (2 checks), S4 results format template
- [x] 1.2 Verify check IDs are sequential and all spec scenarios are covered

## 2. Skill definition

- [x] 2.1 Create `.claude/skills/e2e-test/skill.md` with frontmatter, preflight flow, 2 parallel Haiku agent prompts (with dynamic source name injection), Opus FAIL re-check, S3 multi-tool execution, and report generation to `e2e/E2E-TEST-RESULTS-<date>.md`

## 3. Validate

- [x] 3.1 Verify skill file has correct frontmatter (name, description)
- [x] 3.2 Verify test plan covers all 3 MCP tools with happy path, error path, and edge cases
- [x] 3.3 Verify Haiku prompts include the exact tool names and validation criteria from the test plan
