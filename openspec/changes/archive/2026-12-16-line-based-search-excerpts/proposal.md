## Why

An excerpt of `search_docs` is one window of 200 characters of the flattened section body around the first occurrence of the rarest query term. The agents of the value benchmark ask for setting names and default values, and those stand in code lines and table rows that the window usually misses: with the queries the Haiku agents really sent, the search outputs show 36 of the 106 facts the tasks need (9 of 30 for the `docfx` tasks, 27 of 76 for the `llms` tasks). So nearly every run pays for a `read_page` call of 1500 to 6000 tokens; the one run that answered from two searches alone was the cheapest of its arm.

## What Changes

- The excerpt of a hit is built from lines: the lines of the section body that contain query terms, the ones worth most first, a line inside a code fence, a line with `=` and a table row counted 1.5 times, up to 300 characters, joined in page order with ` ... `. A line longer than 160 characters is cut around its rarest query term. Code fence marks are not shown.
- The description of `search_docs` says that one search per question is usually enough. Over 55 benchmark runs 11 of 97 searches were a rewording sent together with the first one.
- The answerability evaluation gains a search-only measure: the queries a model wrote for each task (first Haiku run of each task in the benchmark) are run through `search_docs` and the facts visible in the outputs are counted, with its own snapshots. The report of the scripted agent also states the facts found in the search output alone.

Two variants were measured and rejected: a window of 200 characters centred on the place where the query terms stand closest (35 of 106 facts, no gain), and the line-based excerpt with 200 characters (35 of 106) and with 400 characters (55 of 106 for 34% more text; 300 gives 52 of 106 for 14% more text).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `lookup-tools`: how the excerpt of a search hit is chosen.
- `answerability-eval`: search-only measure with agent queries.

## Impact

- `src/Snotra/Lookup/SectionSearch.cs`, the description in `src/Snotra/Tools/SearchDocsTools.cs`.
- `src/Snotra.Tests`: excerpt tests, `Eval/` (agent queries, search-only evaluator, snapshots).
- A search result grows by about 230 characters on average (about 70 tokens). Ranking, the `Read:` line and `read_page` are unchanged.
