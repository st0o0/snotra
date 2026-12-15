## 1. Plan

- [x] 1.1 Add the tool-rule sentence and the tool-call list wording to the subject prompt in `benchmark/BENCHMARK-PLAN.md`
- [x] 1.2 Add the `Grading` section (equivalent spellings, even application)
- [x] 1.3 Add `Grader notes` to the report format
- [x] 1.4 Confirm every task prompt, rubric and arm paragraph is byte-identical to the previous plan

## 2. Scripts

- [x] 2.1 Write `.claude/skills/value-benchmark/scripts/grader-prompt.js` (set-independent, random order, state file, error on a missing subject)
- [x] 2.2 Write `.claude/skills/value-benchmark/scripts/report.js` (tasks and areas from the plan, repeats by name, excluded and not graded from the state file, problems printed)
- [x] 2.3 Reproduce the per-arm summary, per-task table, stability table and verdicts of `benchmark/BENCHMARK-RESULTS-2026-12-15.md` with `report.js` from the session transcript
- [x] 2.4 Check the error paths: missing subject, missing grade line

## 3. Skill

- [x] 3.1 Update the subject prompt and the grader prompt in `.claude/skills/value-benchmark/skill.md`
- [x] 3.2 Describe batches by task, graders as tasks settle and the grader prompt file
- [x] 3.3 Describe grader anomalies and the `Grader notes` section
- [x] 3.4 Describe the helper scripts, the state file and the manual fallback

## 4. Validate

- [x] 4.1 Check plan and skill against the delta specs of this change
- [x] 4.2 `openspec validate harden-benchmark-runs --strict`
- [x] 4.3 Confirm no file under `src/` changed
