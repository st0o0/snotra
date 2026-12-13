## 1. Preparation

- [x] 1.1 Read `e2e/E2E-TEST-PLAN.md` and `.claude/skills/e2e-test/skill.md` as the model for plan and skill
- [x] 1.2 List the `anvil` and `terp` pages with snotra `list_pages` and read the `Hard rules` section of `AGENTS.md` to know which rules tasks must not rely on

## 2. Benchmark plan

- [x] 2.1 Create `benchmark/BENCHMARK-PLAN.md` with the sections preflight, tasks, arms, metrics, decision rule and report format
- [x] 2.2 Write 12 tasks (at least 4 `anvil`, 4 `terp`, 2 both), each with id, prompt, source page and a rubric of 2 to 4 concrete criteria taken from that page (read each page with snotra `read_page` before writing its rubric)
- [x] 2.3 Check every rubric criterion against the `Hard rules` in `AGENTS.md` and replace any task a subject could solve from them alone
- [x] 2.4 Write the three arm paragraphs (`none`, `web`, `snotra`) so the task prompt is identical apart from that paragraph, and the subject output format (answer plus tool-call list)
- [x] 2.5 Write the metrics section (criteria met, tokens, tool calls, `n/a` handling), the decision rule over the `web` and `none` arms, and the report template

## 3. Skill definition

- [x] 3.1 Create `.claude/skills/value-benchmark/skill.md` with frontmatter (name, description) and the optional model argument (default Haiku)
- [x] 3.2 Write the preflight: snotra tools present, both sources loaded, both `llms.txt` URLs fetchable, abort otherwise
- [x] 3.3 Write the subject launch: one subagent per task and arm, prompt template with the arm paragraph, parallel batches, usage data captured per subject
- [x] 3.4 Write the arm check: compare each tool-call list with the arm, discard and repeat a violating cell once, record discarded runs and count mismatches
- [x] 3.5 Write the blind grading: per task a Sonnet grader with rubric and shuffled answers under opaque ids, output met or not met per criterion with a reason, mapping back to arms afterwards
- [x] 3.6 Write the report generation to `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md` with the verdict derived only from the decision rule, and the rules "never edit the plan during a run" and "no task dropped or reworded"

## 4. Validate

- [x] 4.1 Verify the plan against `specs/value-benchmark-plan/spec.md`: 12 tasks, source split, rubric sizes, three arms, decision rule, report format
- [x] 4.2 Verify the skill against `specs/value-benchmark-skill/spec.md`: preflight abort, cell isolation, blind grader input, harness metrics, plan integrity
- [x] 4.3 Dry-run one task in all three arms by hand (3 subjects, 1 grader) and confirm the usage data, the tool-call lists and the grader output have the expected shape; fix the prompts if not
- [x] 4.4 Confirm no file under `src/` changed; run `dotnet format src/snotra.slnx --verify-no-changes` and `dotnet run --project src/Snotra.Tests/Snotra.Tests.csproj` to confirm the repository is still green
- [x] 4.5 Leave the first full run to the user (`/value-benchmark`); do not start it as part of this change
