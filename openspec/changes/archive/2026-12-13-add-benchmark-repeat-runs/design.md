## Context

`benchmark/BENCHMARK-PLAN.md` fixes "1 run per cell" in its introduction, its decision rule sample line and its report template. `.claude/skills/value-benchmark/skill.md` starts one subject per task and arm and one grader per task.

Anvil pages that apply: none, the change adds no C# code.

## Goals / Non-Goals

**Goals:**

- A verdict that does not turn on one subject's run.
- Reports of repeated runs that stay comparable with the two reports of 2026-12-13.

**Non-Goals:**

- Statistical tests or confidence intervals.
- New tasks, rubrics or arms.
- Changing the decision rule.

## Decisions

### Runs as a skill argument, default 1

`/value-benchmark [model] [set] [runs]`, `runs` an integer from 1 to 5. The default stays 1 so that a plain invocation costs what it cost before. The plan describes the general case; the number is chosen per invocation and printed in the report.

### Sums for criteria, means for cost

`C(arm)` is the sum of criteria met over all graded runs of all cells of the arm; the denominator grows with the runs. `T(arm)` is the mean tokens over all runs. The decision rule text needs no change beyond saying "graded runs" where it said "graded cells". With equal denominators the sums compare directly; with excluded runs the shares are compared, as the rule already says.

### One grader per task, all runs in one list

The grader sees every answer of the task (arms times runs) under opaque ids in one shuffled list. This keeps one grader's reading of the rubric constant across arms and runs. With 5 runs that is 15 answers, which fits a grader prompt.

### Violations are handled per run

A violating run is discarded and that run is repeated once with a fresh subject. If the repeat violates too, the run is excluded; the other runs of the cell stay.

### Stability table

Per task and arm: the number of runs in which every criterion was met, out of the graded runs. It shows whether a difference comes from one task or one run, which the sums hide. It is information only and does not enter the verdict.

### Batching

Subjects are still started in parallel batches of about 12. The plan states the totals: tasks times 3 arms times runs.

## Risks / Trade-offs

- [Cost grows linearly with the runs] → Default 1, cap 5, totals stated before the run starts.
- [One grader with 15 answers grades less carefully] → Output format is one line per answer and criterion and is checked for completeness as before.
- [Runs are not independent of each other in time (site availability)] → Accepted; the report lists failed fetches as before.

## Open Questions

None.
