## 1. Word forms

- [x] 1.1 Write failing tests in `TokenizerTests` for the suffix rules (`-ing`, `-ed`, `-ion`, final `e`, doubled consonant, short words) and adjust the existing expectations for folded forms
- [x] 1.2 Implement the rules in `Tokenizer.Fold`
- [x] 1.3 Add search tests for the scenarios "Verb in the query, gerund in the heading", "Verb and noun" and "Doubled consonant"

## 2. Heading share

- [x] 2.1 Write a failing test for "Heading match against repetition in a short body"
- [x] 2.2 Keep the heading words in `IndexedSection` and add the heading share in `SectionSearch.Score`

## 3. Eval

- [x] 3.1 Raise the floors in `RetrievalBaselineTests` to the values of the delta spec
- [x] 3.2 Review the received baseline against the proposal table and approve it as the new snapshot

## 4. Verify

- [x] 4.1 `dotnet build src/snotra.slnx` with 0 warnings, all tests green
- [x] 4.2 `dotnet format src/snotra.slnx --verify-no-changes` and `dotnet slopwatch analyze -d . --fail-on warning`

## Notes

<!-- measured values after the change -->

Measured on the fixture after the change (38 golden queries, 12 hold-out queries):

| | hit@1 | hit@5 | MRR |
|---|---|---|---|
| Overall | 0.474 | 0.921 | 0.649 |
| Keyword | 0.700 | 1.000 | 0.850 |
| Natural language | 0.400 | 0.900 | 0.570 |
| Paraphrase | 0.300 | 0.900 | 0.512 |
| Cross source | 0.500 | 0.875 | 0.667 |
| Hold-out | 0.833 | 1.000 | 0.917 |

- Paraphrase hit@1 fell from 0.400 to 0.300 while its hit@5 stayed at 0.900; the hold-out queries lost one first rank (0.917 to 0.833). Both are accepted for the gain in the other categories.
- The test for the heading share fails with `HeadingShare = 0` and passes with 0.25. The share decides between sections of comparable length; a section many times longer than the average still loses to a short one.
- 357 tests green, 0 warnings, format clean, slopwatch 0 issues.
