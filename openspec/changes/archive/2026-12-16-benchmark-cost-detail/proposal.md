## Why

The report column `Tokens minus none` is read as the cost of documentation access: web +12692, snotra +14081 in the run of 2026-12-15. The transcripts of the 54 subjects show that it is not. The harness total is the context of the last model call plus its output, and about 10500 tokens of the difference to the `none` arm are a listing the harness adds after the first tool call of any subject. The documentation itself cost about 1900 tokens per run in the `web` arm and 3600 in the `snotra` arm, while the `web` arm made 5.7 model calls per run against 3.6 and processed 369k tokens per run against 229k. `WebFetch` also reads each page with a model whose usage is not in the subject's tokens. A reader of the report cannot see any of this.

## What Changes

- The plan explains how to read the token metric: what the harness total is, the fixed step after the first tool call, and the unmetered reading of `WebFetch`.
- The report gains a `Cost detail` table per task set: mean model calls, output tokens and tokens processed per run and arm, taken from the transcripts of the subjects. It is information only.
- `report.js` computes that table when it is given the folder of the subjects' transcripts.
- The decision rule, the metrics it uses and every existing column are unchanged, so earlier reports stay comparable.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `value-benchmark-plan`: note on the token metric, `Cost detail` table in the report format.
- `value-benchmark-skill`: `report.js` computes the cost detail.

## Impact

- `benchmark/BENCHMARK-PLAN.md`, `.claude/skills/value-benchmark/skill.md`, `.claude/skills/value-benchmark/scripts/report.js`.
- No code under `src/` changes.
