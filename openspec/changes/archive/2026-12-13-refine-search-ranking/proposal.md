## Why

After `improve-search-ranking` the retrieval eval stands at hit@1 0.421, hit@5 0.868 and MRR 0.602 over the 38 golden queries. Two patterns remain in the misses:

- A query and the page use different forms of one word: `how should I name actors` does not find the section `Naming`, `validate` does not match `Validation`, `blocking` does not match `block`. Only plurals are folded today.
- A section whose heading holds the query word loses to a short section that repeats the word in its body: `TimeProvider` ranks an API member above the section `TimeProvider, not DateTime`.

An agent that does not find the section in the first results searches again or reads the wrong section, and each of those calls costs more than the search.

## What Changes

- Word forms are folded further: the endings `-ing`, `-ed` and `-ion` and a final `e` are removed after the plural is folded, so `name`, `naming` and `named` meet, and `validate` meets `validation`.
- A query word that stands in the heading of a section adds a fixed share of its rarity to the score, on top of the weighted count it already has and independent of the length of the section.
- The quality floors of the retrieval eval are raised to the values measured after the change, and the baseline snapshot is replaced.

Measured on the fixture before the proposal was written (38 golden queries / 12 hold-out queries):

| | hit@1 | hit@5 | MRR | hold-out hit@1 | hold-out MRR |
|---|---|---|---|---|---|
| before | 0.421 | 0.868 | 0.602 | 0.917 | 0.933 |
| word forms only | 0.447 | 0.895 | 0.615 | 0.833 | 0.871 |
| word forms and heading share 0.25 | 0.474 | 0.921 | 0.649 | 0.833 | 0.917 |

Tried and rejected: a heading share of 0.5, 0.75 and 1.0 (lower MRR), and limiting the result list to one or two sections per page (hit@5 falls to 0.737 and 0.842, because the wanted section is often the third hit of the right page).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `lookup-tools`: search matches further word forms and counts a heading match apart from the section length.
- `retrieval-eval`: quality floors raised.

## Impact

- `src/Snotra/Lookup/Tokenizer.cs`, `src/Snotra/Lookup/SectionSearch.cs`, `src/Snotra/Models/IndexedSection.cs`.
- Tests in `src/Snotra.Tests/Lookup` and `src/Snotra.Tests/Eval` (floors, baseline snapshot).
- No change to tool signatures, the cache or the source kinds. The index is built in memory, so nothing is migrated.
