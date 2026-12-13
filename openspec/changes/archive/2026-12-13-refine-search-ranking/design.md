## Context

`Tokenizer.Fold` folds a lowercase plural to its singular. `SectionSearch.Score` is BM25 over the weighted word counts of a section (heading words count three times) plus a half-weighted page term. The retrieval eval in `src/Snotra.Tests/Eval` measures hit@1, hit@5 and MRR on a frozen fixture and holds a snapshot and floors.

Anvil pages that apply: `/csharp/coding-standards/`, `/csharp/type-design/`, `/testing/philosophy/`, `/testing/assertions/`, `/testing/snapshot-testing/` if present.

## Goals / Non-Goals

**Goals:**

- A query finds a section that uses another form of the same word.
- A heading match is not outranked by repetition in a short body.
- Every step is measured on the golden set and on the hold-out queries.

**Non-Goals:**

- Synonyms or embeddings.
- A full Porter stemmer.
- Changing the result format or limiting sections per page.

## Decisions

### Four suffix rules instead of a stemmer library

After the plural is folded, one of `-ing`, `-ed`, `-ion` is removed when at least three letters remain; a doubled final consonant left by `-ing` or `-ed` is reduced to one (`stopped` to `stop`), except `ll`, `ss` and `zz`; then a final `e` is removed when more than three letters remain. Query and index use the same function, so a rule that produces an odd stem (`gate` to `gat`) is harmless as long as it is applied on both sides. The cost is conflation of unrelated words with the same stem (`option` and `opt`), which the rarity weighting dampens.

A full Porter stemmer was rejected: about 150 lines of rules for a gain that the eval cannot distinguish from these four, and more conflation. A package was rejected: a dependency for one function, and Native AOT must stay clean.

### Heading share as a separate term

For each query word that stands in the heading of a section, `HeadingShare (0.25)` times the rarity of the word is added to the score. Unlike the weighted count, this term does not shrink when the section is long and does not grow when the body repeats the word. 0.25 was the best of the measured values 0.25, 0.5, 0.75 and 1.0.

The indexed section keeps the heading words in their own dictionary, next to the section weights and the page weights.

### Floors follow the measurement

The floors are set to the measured values after the change, rounded down to three decimals, where they are higher than the current floors. A floor is never raised above what was measured.

### Hold-out

The hold-out queries lose one first rank through word folding (`enforce layering rules between projects automatically`, rank 1 to 4, still in the first five). That is accepted and recorded; the hold-out set is not used for tuning and its floor is not changed.

## Risks / Trade-offs

- [Tuning on 38 queries fits the fixture] → Only two changes with a plain reason each; the hold-out result is reported next to the gain; rejected variants are listed.
- [Odd stems appear in tests and debugging] → They never appear in tool output; excerpts and headings are printed from the original text.
- [Conflation lowers precision on other sites] → The value benchmark on getakka.net runs after this change.

## Open Questions

None.
