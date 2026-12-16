## 1. Section reading

- [x] 1.1 Tests in `MarkdownSectionsTests`: large parent returns own text and the list with sizes, small parent returns its sub-sections, named sub-section of a large parent is returned and left out of the list, list left out when empty, nested sizes include deeper levels
- [x] 1.2 Implement the size limit, own text and sub-section list in `MarkdownSections`
- [x] 1.3 Tool test in `ReadPageToolsTests` for a large section, and the new sentence in the description of `read_page`

## 2. Evaluation

- [x] 2.1 Add the fixture `Fixtures/eval-docfx/akka` (index and seven pages) and document it in the fixture README
- [x] 2.2 Load it as a separate fixture; test that it holds its pages and that the anvil and terp fixture is unchanged
- [x] 2.3 Add the tasks D01 to D06 with facts; test that every literal is on its page
- [x] 2.4 Snapshot of the docfx report and the cost test; record the figures before and after the change to `read_page` in the notes below

## 3. Validate

- [x] 3.1 Review and approve the changed answerability snapshot of T01 to T12; adjust floors only if the measured values of the approved code moved
- [x] 3.2 `dotnet build`, all tests, `dotnet format --verify-no-changes`, `dotnet slopwatch analyze -d . --fail-on warning`
- [x] 3.3 `openspec validate read-sections-without-children --strict`

## Notes

Answerability evaluation, scripted agent (one search with the task prompt, then the first two `Read:` lines):

| Set | Before | After (limit 6000) |
|-----|--------|--------------------|
| docfx D01 to D06 | 30/30 facts, 108479 chars retrieved, baseline 111964 | 29/30 facts, 82955 chars (-24%) |
| llms T01 to T12 | 63/76 facts, 72772 chars | unchanged |

- The fact the docfx run no longer reaches in two reads is `active-strategy = keep-majority`: it sits in the sub-section `Keep Majority`, which the read now lists with its size instead of returning it.
- Largest single effect: D04 from 41892 to 21150 characters, because a hit on the page title no longer returns the whole page.
- A limit of 4000 was tried first and rejected: 56/76 facts for T01 to T12 (T03 from 9 to 3).
- Floors of T01 to T12 are unchanged because its report is unchanged.
- Not done here: reinstalling the local tool and a benchmark run with Haiku, which is what shows whether agents follow the sub-section list.
