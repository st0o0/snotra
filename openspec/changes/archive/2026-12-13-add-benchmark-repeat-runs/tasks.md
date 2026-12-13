## 1. Plan

- [x] 1.1 Describe runs per cell in `benchmark/BENCHMARK-PLAN.md` (introduction, Metrics, Arm check per run) without changing any task, rubric or arm paragraph
- [x] 1.2 Say "graded runs" in the decision rule where it says "graded cells"; change nothing else in the rule
- [x] 1.3 Extend the report template: runs per cell from the invocation, sample line with the runs, per-task cells summed over runs, stability table

## 2. Skill

- [x] 2.1 Add the `runs` argument (1 to 5, default 1) and its validation to `.claude/skills/value-benchmark/skill.md`
- [x] 2.2 Update subject counts, naming (`bench-<task>-<arm>-<run>`), batching, per-run arm check, grader input over all runs, computation and report steps

## 3. Validate

- [x] 3.1 Check plan and skill against the delta specs of this change
- [x] 3.2 Confirm every task, rubric and arm paragraph is byte-identical to the previous plan
- [x] 3.3 Confirm no file under `src/` changed by this change

## 4. Run

- [x] 4.1 With the improved tool installed and the server reconnected, run the `docfx` set on Haiku with 3 runs per cell and write the report
- [x] 4.2 Record the result in the notes below

## Notes

Run of 2026-12-13, Haiku, set `docfx`, 6 tasks, 3 runs per cell (54 subjects, 6 graders), snotra `0.1.0-local.20261213b` with the changes `tighten-search-read-handoff` and `refine-search-ranking`. Report: `benchmark/BENCHMARK-RESULTS-2026-12-13-3.md`.

| Arm | Criteria met | Mean tokens | Mean tool calls |
|-----|--------------|-------------|-----------------|
| none | 43/72 (59.7%) | 53871 | 0.00 |
| web | 64/72 (88.9%) | 66461 | 5.28 |
| snotra | 72/72 (100.0%) | 67274 | 3.17 |

- Verdict: snotra vs web "adds value", snotra vs none "adds value".
- Stability: `snotra` met every criterion in 18 of 18 runs, `web` in 15 of 18 (all three D06 runs failed), `none` in 5 of 18.
- The gap to `web` is still one task (D06), but it held in all three runs, so it is not one subject's bad run.
- Against the 1-run report of the same day the `snotra` arm went from 4.50 to 3.17 mean tool calls and from 68376 to 67274 mean tokens. It still uses about 800 tokens more per run than `web`.
- No arm violation, no excluded run. Two tool-call count mismatches (D05 `web` runs 1 and 2).
- The plan was unchanged by the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e`).
