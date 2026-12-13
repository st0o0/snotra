## Why

snotra claims to give agents the right documentation with fewer tokens than the alternatives, but nothing measures that. The E2E run proves the tools respond; it does not show whether an agent with snotra produces more convention-compliant results, or does so more cheaply, than an agent with no documentation or an agent that fetches the same sites over the web. Without that comparison the question "does snotra add value" is answered by opinion.

## What Changes

- Add a benchmark plan, `benchmark/BENCHMARK-PLAN.md`, with 12 tasks whose correct answer depends on details in the `anvil` and `terp` documentation, each with a fixed rubric of objectively checkable criteria.
- Define three arms that solve the same tasks: `none` (no documentation access), `web` (WebFetch on the sites' `llms.txt` and pages), `snotra` (the three snotra MCP tools).
- Add a skill, `/value-benchmark`, that runs one isolated subagent per task and arm, has the answers graded blind against the rubric, and records criteria met, tokens and tool calls.
- Write results to `benchmark/BENCHMARK-RESULTS-<date>.md` with a per-task table, a per-arm summary and a verdict derived from a decision rule that the plan fixes in advance.
- No change to production code, tools or packages.

## Capabilities

### New Capabilities

- `value-benchmark-plan`: the task set, rubrics, arms, metrics, decision rule and report format of the benchmark.
- `value-benchmark-skill`: the `/value-benchmark` skill that executes the plan with subagents, grades blind and writes the report.

### Modified Capabilities

None.

## Impact

- `benchmark/BENCHMARK-PLAN.md`: new.
- `.claude/skills/value-benchmark/skill.md`: new.
- `benchmark/BENCHMARK-RESULTS-<date>.md`: written by each run.
- A run starts 36 subject subagents plus graders and needs network access for the `web` arm; it is started by the user, never automatically.
