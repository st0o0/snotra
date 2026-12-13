## Why

Nothing in the repository measures whether `search_docs` returns the right section. The unit tests cover mechanics and the E2E run checks output format only, so 18/18 passing says nothing about retrieval quality. A first manual probe already found a miss: `how to register an actor with backoff supervision` ranks "Hard rules block" from `/ai/claude-md.md` first and returns neither `/akka/backoff.md` nor `/akka/actor-registration.md` from the terp source in the top 5, because `SectionSearch.Score` counts raw substring hits without stop words, word boundaries or length normalisation. Ranking cannot be improved safely until it can be measured.

## What Changes

- Add a frozen documentation fixture: a copy of the `anvil` and `terp` sources (page index and page markdown) under the test project's fixtures.
- Add a golden set of 30 to 40 queries, each with a category (keyword, natural language, paraphrase, cross-source) and the acceptable targets (source, path, optional heading).
- Add an evaluation that runs every golden query through the same search path as the `search_docs` tool and computes hit@1, hit@5 and MRR, overall and per category.
- Add a snapshot test that records the metrics and the rank of every golden query, so any ranking change shows up as a reviewed diff.
- The known failing query is part of the golden set and is recorded in the baseline as a miss.
- No change to ranking, tools or tool output. The ranking fix is a follow-up change measured against this baseline.

## Capabilities

### New Capabilities

- `retrieval-eval`: frozen documentation fixture, golden query set, ranking metrics and the baseline snapshot that makes search quality measurable.

### Modified Capabilities

None.

## Impact

- `src/Snotra.Tests/Fixtures/eval/`: new fixture files (about 96 markdown pages and two page indexes).
- `src/Snotra.Tests/Lookup/`: new evaluation types, golden set and snapshot test with its `.verified.txt`.
- No production code, package or public behaviour changes.
- Test run time grows by one search pass over the fixture per golden query.
