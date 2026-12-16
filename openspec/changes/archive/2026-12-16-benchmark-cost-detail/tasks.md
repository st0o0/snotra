## 1. Plan

- [x] 1.1 Add `Reading the token metric` to the Metrics section of `benchmark/BENCHMARK-PLAN.md`
- [x] 1.2 Add the `Cost detail` table to the report format
- [x] 1.3 Leave every task, rubric, arm paragraph and the decision rule unchanged

## 2. Skill

- [x] 2.1 `report.js`: optional transcript folder, `Cost detail` table, problems for a missing transcript or missing usage
- [x] 2.2 Describe the argument and the report section in `skill.md`

## 3. Validate

- [x] 3.1 Run `report.js` on the run of 2026-12-15 with and without the folder
- [x] 3.2 `openspec validate benchmark-cost-detail --strict`

## Notes

`report.js` on the `docfx` run of 2026-12-15 with the transcript folder: `no problems`; none 1.6 model calls, 2359 output tokens, 90079 tokens processed; web 5.7, 2799, 369444; snotra 3.6, 1857, 228893.
