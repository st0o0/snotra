## Why

The LLM benchmark shows whether agents with snotra answer documentation tasks better than agents that fetch the sites, but it needs model subjects and cannot run in CI. A change to ranking, search output or section reading can silently destroy the value of the tools. A deterministic proxy that runs as ordinary tests closes that gap.

## What Changes

- Add an answerability evaluation to the test project: 12 answer tasks (one per `llms` benchmark task), each with the facts its answer needs, taken literally from the frozen fixture pages.
- A scripted agent runs each task prompt through the real `search_docs` and `read_page` tool classes (one search, then the hit sections of the first two pages) and the evaluation measures which facts reach the agent, in how many calls and how many characters, against a whole-page baseline.
- A Verify snapshot records the per-task and total result; floor tests fail when the share of facts found or the number of answerable tasks drops, or when the retrieved text is no longer smaller than the baseline.
- A data check proves every fact literal occurs on its fixture page.
- Document what the evaluation measures and what it does not.

No production code changes.

## Capabilities

### New Capabilities

- `answerability-eval`: a model-free evaluation of whether the snotra tools deliver the facts a task needs, at what call and text cost.

### Modified Capabilities

None.

## Impact

- Test project only: new files under `src/Snotra.Tests/Eval/`, a small accessor on `EvalFixture`, one approved snapshot.
- `src/Snotra.Tests/Fixtures/eval/README.md` and `README.md` gain a short section.
- Runs in the existing CI test job; no workflow change.
