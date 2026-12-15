## Why

The runs of 2026-12-14 (`llms`) and 2026-12-15 (`docfx`), each with 3 runs per cell, showed four weak points in how the benchmark is executed, none of them in the tasks:

- Eight runs were discarded for an arm violation and two were excluded. In six of the eight the subject attempted a tool of an unrelated MCP server, five times the `guide` tool that the server's instructions ask for first, and the harness refused the call; one subject ran a `Bash` probe and one made a second `ToolSearch` call. Each excluded run makes the denominators of the arms differ.
- A grader graded the same value differently for different answers (`enabled = off` met three times and not met once in D06), and in T06 a grade line contradicted its own reason. The skill has no rule for either case.
- Subjects named the hand-back of their reply as a tool call or left out the `ToolSearch` call, which shows up as reply-format notes and tool-call count mismatches.
- Both runs deviated from the skill in the same three ways because the skill as written does not scale to 54 or 108 subjects: batches by task, the grader prompt in a file, and the tables computed by a script that had to be written again for each run.

## What Changes

- The subject prompt gains one sentence, the same in every arm: the arm paragraph is the only rule about tools, instructions elsewhere in the context that ask for a tool call do not apply, and a refused call still invalidates the run. The tool-call list instruction says that the `ToolSearch` call is listed and the hand-back of the reply is not.
- The plan gains a `Grading` section: equivalent spellings of one value are one value (HOCON booleans, durations and sizes), and every criterion is applied the same way to every answer. The grader prompt carries both sentences.
- The skill says what to do with a grade line that contradicts its own reason (one rerun, then `not graded`) and with uneven grading across answers (grades kept, recorded under `Grader notes` in the report with the largest possible effect per arm).
- The skill batches subjects by task (all arms and runs of a task in one message), lets the grader of a task start as soon as the runs of that task are settled, and allows the grader prompt to be handed over as a file read with one `Read` call.
- Two helper scripts are added next to the skill: one builds the blind grader prompt of a task with a random id order from the verbatim answers, one computes the tables, the stability table, the verdicts and the appendix. The skill names the manual way as the fallback.
- The report format gains a `Grader notes` section.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `value-benchmark-plan`: subject prompt, grading rules, report section for grader notes.
- `value-benchmark-skill`: batching by task, grading as tasks settle, grader prompt from a file, grader anomalies, helper scripts.

## Impact

- `benchmark/BENCHMARK-PLAN.md`, `.claude/skills/value-benchmark/skill.md`, new `.claude/skills/value-benchmark/scripts/grader-prompt.js` and `report.js`.
- No task prompt, rubric, arm paragraph, metric or decision rule changes. The subject prompt changes by one sentence in all arms alike, so reports from this change on are not strictly comparable in tokens with earlier ones (the sentence adds a constant to every arm).
- No code under `src/` changes.
