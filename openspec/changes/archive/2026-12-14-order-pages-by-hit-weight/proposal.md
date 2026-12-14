## Why

The answerability eval shows that one search with a task prompt delivers every needed fact for only 6 of 12 tasks (52 of 76 facts). Two causes are in the output, not in the scoring: a page with several medium hits is printed after a page with one slightly better hit, and five sections are too few when the needed sections sit on one page.

## What Changes

- `search_docs` orders the pages by the summed score of their hit sections instead of by their best hit.
- The default limit of `search_docs` rises from 5 to 6 sections.
- The scripted agent of the answerability eval follows the new default; the snapshot and floors are raised to the measured values (63 of 76 facts, 8 of 12 tasks, retrieved text 0.57 of the whole-page baseline).

Tried and rejected, measured on both evals: a larger stop word list (fewer facts), a BM25 score over the whole page (better retrieval hit@1, fewer facts because hits bunch on one page), a cap of sections per page (lower hit@5), and handing over neighbouring sections of a hit page (few facts for much text).

## Capabilities

### New Capabilities

### Modified Capabilities
- `lookup-tools`: page order of grouped search hits, default search limit
- `answerability-eval`: limit used by the scripted agent

## Impact

`PageGrouping`, `SearchDocsTools` (default and descriptions), `ScriptedAgent`, tests and snapshots, README and fixture README. The ranking of sections and the retrieval eval are unchanged.
