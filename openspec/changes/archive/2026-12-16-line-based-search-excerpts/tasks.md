## 1. Measure

- [x] 1.1 State the facts found in the search output alone in the report of the scripted agent
- [x] 1.2 Add the agent queries of the 18 tasks and the search-only evaluation with a snapshot per task set
- [x] 1.3 Record the figures of the unchanged excerpt

## 2. Excerpt

- [x] 2.1 Try the centred window and the line-based excerpt at 200, 300 and 400 characters against the search-only measure
- [x] 2.2 Tests for the line-based excerpt: long line cut around the rarest term, lines joined in page order without fence marks, budget and value lines, table row, no matching line, empty body
- [x] 2.3 Implement the line-based excerpt with 300 characters in `SectionSearch`
- [x] 2.4 Add the sentence on repeated queries to the description of `search_docs`

## 3. Validate

- [x] 3.1 Review and approve the changed snapshots (answerability, search-only, tool list)
- [x] 3.2 `dotnet build`, all tests, `dotnet format --verify-no-changes`, `dotnet slopwatch analyze -d . --fail-on warning`
- [x] 3.3 `openspec validate line-based-search-excerpts --strict`

## Notes

Search-only measure (40 agent queries, 18 tasks): facts visible 36/106 before, 52/106 after; characters of all outputs 60064 before, 68515 after (+14%).

| Set | Before | After |
|-----|--------|-------|
| docfx D01 to D06 | 9/30 facts, 20927 chars | 17/30 facts, 23900 chars |
| llms T01 to T12 | 27/76 facts, 39137 chars | 35/76 facts, 44615 chars |

Scripted agent (search with the task prompt, then two reads): facts in the search output alone 20/76 to 28/76 (llms) and 3/30 to 11/30 (docfx); facts found with the reads unchanged at 63/76 and 29/30; retrieved characters 72772 to 78699 and 82955 to 85223.

Not measured here: whether agents read less often. That needs a benchmark run.
