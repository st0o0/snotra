## Why

The value benchmark runs every cell once. In the `docfx` run of 2026-12-13 the verdict over the `web` arm rests on one cell: D06 `web` scored 0 of 4 because the subject did not find the page, and the other five tasks were level. One different run of that cell would have turned the verdict. Small gains from changes to the tools cannot be told from that noise.

## What Changes

- The plan allows more than one run per cell. A run is one fresh subject; the runs of a cell use the identical prompt.
- The skill takes the number of runs as a third optional argument (`1` to `5`, default `1`).
- Criteria are summed over all graded runs of an arm; tokens and tool calls are means over all runs of an arm. The decision rule is unchanged and works on these sums and means.
- The grader of a task receives the answers of all runs of all arms in one shuffled list.
- An arm violation discards one run and repeats that run once, as before per cell.
- The report states the runs per cell, shows per task and arm the criteria over all runs, and adds a stability table: per task, in how many runs each arm met every criterion.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `value-benchmark-plan`: runs per cell, sums and means over runs, stability table in the report.
- `value-benchmark-skill`: runs argument, subject and grader counts per run.

## Impact

- `benchmark/BENCHMARK-PLAN.md` and `.claude/skills/value-benchmark/skill.md`.
- No task, rubric or arm paragraph changes. Reports with 1 run per cell stay comparable.
- No code under `src/` changes.
