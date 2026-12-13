## Context

`DocumentationLibrary.Search` asks `SectionIndex` for the sections of each searchable source, scores each with `SectionSearch.Score(section, terms)` and sorts by score. `Score` counts case-insensitive substring occurrences of each query term in body and heading, with a factor of 10 for the heading. `SearchDocsTools` turns the query into terms with `SectionSearch.Terms` and prints the hits.

The retrieval evaluation in `src/Snotra.Tests/Eval/` measures this path against 38 golden queries on a frozen copy of `anvil` and `terp` (96 pages). Baseline: overall hit@1 0.263, hit@5 0.447, MRR 0.339; keyword 0.900 / 1.000 / 0.950; natural language 0.000 / 0.100 / 0.050; paraphrase 0.100 / 0.300 / 0.183; cross-source 0.000 / 0.375 / 0.130.

Anvil pages that apply: `/csharp/coding-standards/`, `/csharp/type-design/` (sealed types, static pure functions, right collection types), `/testing/philosophy/`, `/testing/assertions/`. The design follows them. Repository guardrails that apply: single project, generic by data (stop words are data, no site or page is named in code), token-efficient output, Native AOT (no reflection, no new package).

## Goals / Non-Goals

**Goals:**

- Questions and multi-word queries find the right section within the default 5 results.
- Keyword queries stay as good as they are.
- The gain is measured by the existing evaluation and guarded by floors.
- Deterministic results, no new dependency, no measurable start-up cost.

**Non-Goals:**

- Semantic search, embeddings, synonyms or query expansion. Paraphrases that share no word with the documentation stay unsolved; the paraphrase floor only forbids a regression.
- Stemming beyond singular and plural.
- Changing the output format of `search_docs`, the excerpt logic's shape, or limiting results per page.
- Persisting an index on disk.

## Decisions

### Tokens instead of substrings

A tokenizer turns text into lowercase tokens: runs of letters and digits. An identifier in camel or Pascal case additionally yields its parts (`IValidateOptions` gives `ivalidateoptions`, `validate`, `options`; a leading interface `I` is not a part of its own). Query and sections go through the same tokenizer. Matching is token equality, so `to` no longer matches `stop`.

Alternative considered: keep substring matching and add word-boundary checks. Rejected: it fixes one symptom and leaves no place for rarity or length.

### Singular and plural fold to one form

A token longer than 3 characters that ends in `s` (not `ss`) is indexed without the `s`; `ies` folds to `y`. Applied to query and sections alike. No further stemming: aggressive stemmers conflate identifiers and the documentation is technical.

### BM25 with standard constants

Score of a section is the sum over distinct query tokens of `idf(t) * tf / (tf + k1 * (1 - b + b * len / avgLen))` with `k1 = 1.2`, `b = 0.75` and `idf(t) = ln(1 + (N - df + 0.5) / (df + 0.5))`. `N`, `df` and `avgLen` are taken over the sections actually searched, so a search limited to one source ranks by that source's statistics. The constants are the textbook values and are not tuned on the golden set.

Alternative considered: TF-IDF without length normalisation. Rejected: the dominant failure is one long section winning by volume.

### Fields: heading, page context, body

The term frequency of a section is a weighted sum over its own fields: body 1, section heading 3. A part of an identifier counts half of a whole word, so `PassivationTimeout` is found by `passivation` but ranks below a section that uses the word itself. Length normalisation uses the words of heading and body.

Page title (weight 2) and page description (weight 1) come from the page index entry (`PageEntry`) and apply to every section of the page, so a section "Defaults" on the page "Backoff helpers" is found by `backoff defaults`. They are scored as a separate term, `0.5 * idf * w / (w + k1)`, without length normalisation. The first implementation added them to the section's own term frequency; the evaluation showed the defect the risk list predicted: every short section of an API reference page inherited the full title match plus the short-section bonus and filled the top results (`PortFinder` fell to rank 9, `AsyncLock` out of the top 10). Scoring the page context separately and at half weight fixed that. This is the one weight change the design allowed for.

The existing rule "a heading match outranks a body match" stays a spec scenario and a unit test.

### Stop words as data, with a fallback

A short list of English function words (`a`, `an`, `the`, `to`, `of`, `in`, `on`, `for`, `with`, `and`, `or`, `is`, `are`, `do`, `does`, `how`, `what`, `when`, `which`, `should`, `can`, `i`, `my`, `it`, `this`, `that`, `be`, `use`) lives in one static data class next to the tokenizer. They are dropped from the query when at least one other token remains; a query of stop words only is searched as given. Sections are indexed unfiltered, so the fallback works.

IDF alone already lowers these words; the list removes the remaining noise and keeps excerpts anchored on content words.

### Tokenise once, in `SectionIndex`

`IndexedSection` gains the token counts per field and the body length, built when the source's sections are built and dropped by the existing `Invalidate`. Document frequencies are computed per search over the selected sections (a few hundred dictionary lookups per query token). No cache of statistics, so there is nothing to keep consistent across source filters.

### Score type and ordering

`SectionHit.Score` becomes `double`. Hits are ordered by score descending; the sort is stable, so equal scores keep source, page and section order. Sections with a score of 0 are not hits, as today.

### Excerpt anchors on the rarest matched word

`Excerpt` keeps its shape (200 characters with lead-in) but starts at the first occurrence of the matched query token with the highest IDF, found as a whole word, instead of the first occurrence of any term as a substring.

### Tool description

`search_docs` and its `query` parameter say that a question or keywords are accepted. The server instructions and the README table are aligned if they say "keywords" only.

### Guarding against fitting to the golden set

38 queries are few. Only general mechanisms are used, constants are standard, and no query-specific rule is allowed. After the implementation is complete and the floors hold, at least 10 new hold-out queries are written from the documentation without running them first, marked as hold-out, and reported as their own line in the snapshot. Their result is reported as measured; a poor hold-out result is a finding and does not trigger tuning within this change.

### Floors

A floor test asserts per category what the spec lists. Floors are set below the expected result to guard against regressions, not as targets to tune towards. If the mechanisms above do not reach a floor, the work stops and the gap is reported; the floor is then lowered in the spec with the measured value stated, instead of adding query-specific logic.

Outcome: the keyword hit@1 floor was planned at 0.900 and is set to the measured 0.600. Keyword hit@5 stays 1.000. The four keyword queries that are no longer first (`PipeTo`, `TimeProvider`, `PortFinder`, `AsyncLock`) are at rank 2 or 3 behind another section about the same symbol, in three cases its API reference page; the old ranking preferred the guide section because it counted raw occurrences in a longer text. Lowering `b` to 0.5 and 0.3 was measured and did not change keyword hit@1, so the standard value stays. Whether a guide section should rank above the reference page of the same symbol is left open.

## Risks / Trade-offs

- [Keyword queries regress because substring matches disappear, e.g. `Backoff` no longer matches `BackoffSupervisor` as a substring] → Camel-case parts are indexed, the keyword floor is hit@1 0.900 and hit@5 1.000, and the per-query lines in the snapshot show any loss.
- [Fitting to the golden set] → Standard constants, no query-specific rules, hold-out queries reported separately.
- [Dotted or hyphenated identifiers split into parts (`Directory.Build.props`)] → All parts are query tokens and rarity-weighted; the keyword golden query covers it.
- [Page-context boost makes every section of a matching page rank, crowding out other pages] → Page fields have low weight and the section's own heading weighs most; watch the snapshot for one page filling the top 5.
- [Plural folding conflates unrelated tokens (`class`/`clas`, `status`)] → `ss` endings are kept; folding is symmetric for query and index, so a wrong fold cannot cause a miss, only a rare extra match.
- [`double` scores make ties rare and order sensitive to floating-point detail] → Deterministic arithmetic on fixed input; the snapshot pins the order.
- [Breaking change of `SectionHit.Score`] → Version 0.x, no external consumer; the tool output does not print the score.

## Open Questions

- Whether results should be limited per page so that one page cannot fill all 5 slots. Left out; decide after the full value benchmark shows how agents use the results.
