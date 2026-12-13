## Why

The retrieval baseline (38 golden queries over the frozen `anvil` and `terp` fixture) shows that `search_docs` only works for exact keywords: keyword hit@5 is 1.000, but natural-language queries reach 0.100, paraphrases 0.300 and cross-source queries 0.375 (overall hit@1 0.263, hit@5 0.447, MRR 0.339). For 26 of 38 queries the first result is the same long section, "Hard rules block" in `/ai/claude-md.md`. Agents ask questions, not keywords: in the benchmark dry run the snotra subject needed three searches and two wrong reads to find one page. The cause is `SectionSearch.Score`: raw substring counts, so `to` matches inside `stop`, every term weighs the same, and long sections win by volume.

## What Changes

- Replace substring counting with whole-word matching on tokens; identifiers are indexed whole and by their camel-case parts.
- Weight terms by rarity across the searched sections and normalise for section length (BM25), so function words and long sections stop dominating.
- Ignore common English function words in a query when it also contains other words.
- Match singular and plural forms of a word.
- Let a section inherit relevance from its page: page title and page description count for every section of the page.
- Keep the rule that a match in the section heading outranks a match in body text.
- Update the `search_docs` tool description: questions are accepted, not only keywords.
- Add quality floors to the retrieval evaluation and re-approve the baseline; the known miss `how to register an actor with backoff supervision` must be found within the top 5.
- Extend the golden set with hold-out queries written after the implementation, to check that the gain is not fitted to the existing 38 queries.
- **BREAKING**: `SectionHit.Score` changes from `int` to `double`. Result order for the same query changes. Output format of `search_docs` is unchanged.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `lookup-tools`: the requirement "Documentation can be searched" changes from substring scoring to whole-word, rarity-weighted, length-normalised ranking with page context.
- `retrieval-eval`: the baseline no longer records the known miss as a miss; quality floors are added and the golden set gains hold-out queries.

## Impact

- `src/Snotra/Lookup/`: `SectionSearch`, `SectionIndex`, `DocumentationLibrary.Search`, new tokenizer and stop-word data.
- `src/Snotra/Models/SectionHit.cs`: score type.
- `src/Snotra/Tools/SearchDocsTools.cs`: tool and parameter descriptions.
- `src/Snotra.Tests/Lookup/` and `src/Snotra.Tests/Eval/`: new unit tests, floors, hold-out queries, re-approved baseline snapshot.
- No new package, no reflection; Native AOT is unaffected.
- README tool table wording if it mentions keywords.
