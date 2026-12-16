## Why

`read_page` returns a named section together with all its sub-sections. In the value benchmark of 2026-12-15 (set `docfx`, Haiku, 3 runs per cell) the agents copied the `Read:` line of `search_docs`, which names every hit heading, and one of them was the parent `Picking a Strategy` of the split brain resolver page: the call returned 17465 characters, of which 9500 were strategies the task did not ask about. That one task accounts for 6400 of the 8300 tokens the `snotra` arm used more than the `web` arm over the six tasks. Where a hit is the title of a page, the read returns the whole page (25470 instead of 1338 characters in one `llms` case). Reads are the larger part of what the tools return: 91k of 157k result tokens over 55 runs.

## What Changes

- `read_page` returns a named section with its sub-sections only when the whole is at most 6000 characters. A larger section is returned as its own text, up to its first sub-heading, followed by a list of its direct sub-sections with their sizes. A sub-section is read by naming it. **BREAKING** for callers that relied on a parent heading returning everything below it.
- When a parent and one of its sub-sections are both named, both are returned in page order; the sub-section is left out of the parent's list.
- The description of `read_page` says so.
- The answerability evaluation gains the six tasks D01 to D06 of the `docfx` set with a frozen copy of their `akka` pages, so that the effect on the pages that motivated the change is measured without a benchmark run.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `lookup-tools`: what `read_page` returns for a heading that has sub-sections.
- `answerability-eval`: tasks and fixture of the `docfx` set.

## Impact

- `src/Snotra/Parsing/MarkdownSections.cs`, `src/Snotra/Tools/ReadPageTools.cs`.
- `src/Snotra.Tests`: section and tool tests, `Eval/` (tasks, fixture loader, snapshots), new fixture `Fixtures/eval-docfx/akka` (seven pages of the Akka.NET documentation, Apache-2.0).
- `search_docs`, its `Read:` line and the ranking are unchanged.
