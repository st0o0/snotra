## 1. Data

- [x] 1.1 Add `AnswerFact`, `AnswerTask` and the 12 tasks with their facts, derived from the rubric criteria of the plan
- [x] 1.2 Add the data check: every fact literal occurs on its fixture page

## 2. Scripted agent and measures

- [x] 2.1 Write failing tests for the scripted agent (calls, pages read, Read-line arguments) and for fact matching
- [x] 2.2 Implement the scripted agent over `SearchDocsTools` and `ReadPageTools` with the named constants
- [x] 2.3 Implement the measures and the whole-page baseline

## 3. Report and floors

- [x] 3.1 Implement the report and approve the Verify snapshot
- [x] 3.2 Add floors from the measured values (facts found share, answerable tasks, cost claim if it holds)

## 4. Docs and verification

- [x] 4.1 Document the evaluation in the README and the fixture README
- [x] 4.2 Confirm the CI job runs the test project on pull requests
- [x] 4.3 Build, tests, format and slopwatch green; archive and `openspec validate --all --strict`
