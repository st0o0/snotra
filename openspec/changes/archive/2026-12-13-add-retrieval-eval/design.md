## Context

`search_docs` splits pages into heading-delimited sections (`SectionIndex`), turns the query into lowercase terms (`SectionSearch.Terms`) and scores each section by raw substring count, with a factor of 10 for the heading (`SectionSearch.Score`). `DocumentationLibrary.Search` sorts by score and takes the limit. Keyword queries work well. Natural-language queries do not: short function words match inside other words (`to` in `stop`, `an` in `and`) and long sections win by volume.

Existing tests use `FakeDocSource` and `FakeLibrary` from `Snotra.Tests.Support`, fixtures under `src/Snotra.Tests/Fixtures/` (copied to the output directory) and Verify for snapshots.

Anvil pages that apply: `/testing/philosophy/`, `/testing/assertions/`, `/csharp/enum-conventions/`, `/csharp/type-design/`, `/csharp/coding-standards/`. The design follows them: exact-value assertions, a category enum that starts with `Unknown = 0`, sealed records, no clock or delay in tests. No deviation.

## Goals / Non-Goals

**Goals:**

- A deterministic, offline measurement of ranking quality on real documentation.
- A baseline that turns every ranking change into a visible, reviewed diff.
- A golden set that covers the query shapes agents actually send.

**Non-Goals:**

- Changing `SectionSearch`, `DocumentationLibrary.Search` or tool output. The ranking fix is a follow-up change.
- Evaluating `read_page`, `list_pages`, or source kinds other than what the fixture contains.
- Measuring agent behaviour, tokens or tool calls (that is `add-value-benchmark`).

## Decisions

### Fixture is the full `anvil` and `terp` content, copied from the cache

The fixture lives in `src/Snotra.Tests/Fixtures/eval/<source>/` with `llms.txt` and the page markdown in the same layout the cache uses. Full content, not a subset: ranking quality depends on the distractors, and a hand-picked subset would flatter the result. Both sites are the user's own, so copying them is fine.

Alternative considered: read the live `~/.snotra` cache. Rejected because results would differ between machines and days and could not be snapshotted.

### Fixture is served through `FakeDocSource`

A small loader reads `llms.txt` with the existing page index parser and feeds pages into `FakeDocSource`, then builds the library with `FakeLibrary.Build`. Section splitting, term extraction, scoring and ordering are the production code. Only file access is replaced.

Alternative considered: run the real `llms` source kind over a `MockFileSystem` cache. Rejected for now: it adds cache layout coupling without measuring anything more about ranking.

### Golden set is C# data, not a JSON file

A static list of `GoldenQuery(string Query, QueryCategory Category, IReadOnlyList<GoldenTarget> Targets)` with `GoldenTarget(string Source, string Path, string? Heading)`. `QueryCategory` is an enum (`Unknown = 0`, `Keyword`, `NaturalLanguage`, `Paraphrase`, `CrossSource`). Compile-checked, no parsing code, reviewable in a diff.

Alternative considered: JSON fixture. Rejected: needs a reader and a string-to-enum mapping for no gain.

### Several acceptable targets per query, heading optional

Many questions are answered by more than one section (a convention page and the matching API page). A query is a hit when the first matching result is any acceptable target. A target without heading accepts any section of the page; use it when the page as a whole is the answer.

### Rank cut-off 10, metrics hit@1, hit@5, MRR

The tool default limit is 5, so hit@5 is what an agent sees by default; hit@1 shows whether the first excerpt is enough; MRR separates "rank 2" from "rank 9". The evaluation asks for 10 results so that MRR can tell near misses from far misses.

### Baseline as a Verify snapshot, no threshold

One snapshot test writes a text report: overall metrics, metrics per category, then one line per query with category, rank (or `-`) and the top result. Metrics are formatted with the invariant culture and a fixed number of decimals. A ranking change fails the test and the diff shows exactly which queries moved; approving the new `.verified.txt` is the review step.

Alternative considered: assert minimum thresholds. Rejected as the only gate: a threshold hides which queries regress as long as the total holds. Unit tests for the metric arithmetic assert exact values on hand-made ranks.

### Golden set is written before looking at ranks

Queries and targets are chosen from the documentation content and from what an agent would ask, then evaluated. Queries are not removed or reworded because they score badly; a bad score is the finding.

## Risks / Trade-offs

- [Golden set is biased towards what the author thinks agents ask] → Mix four categories, take paraphrase and natural-language queries from real session wording where available, and treat the set as extend-only.
- [Fixture goes stale as the sites change] → Acceptable: the fixture measures ranking, not content freshness. A README in the fixture folder states the copy date and how to re-copy; a re-copy is its own commit with a re-approved baseline.
- [Fixture adds about 100 files to the repository] → Plain markdown, small; excluded from nothing, copied to the output directory by the existing `Fixtures/**/*` rule.
- [Ties in score make ranks depend on enumeration order] → The fixture order is fixed and the sort is stable, so results are deterministic; the snapshot would expose any change.
- [A snapshot can be approved carelessly] → The per-query lines make a regression obvious in review; the follow-up ranking change states the expected movement in its proposal.

## Open Questions

- Whether heading-level targets should also be reported separately from page-level hits. Start with one rank per query; add a second metric only if the follow-up change needs it.
