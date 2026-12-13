## 1. Preparation

- [x] 1.1 Read the Anvil pages `/testing/philosophy.md`, `/testing/assertions.md`, `/csharp/enum-conventions.md` and `/csharp/type-design.md` with snotra `read_page`
- [x] 1.2 Read `src/Snotra.Tests/Support/` (`FakeDocSource`, `FakeLibrary`) and the page index parser used for `llms.txt`

## 2. Fixture

- [x] 2.1 Run `snotra refresh`, then copy the cached `anvil` and `terp` content (`llms.txt` and page markdown) to `src/Snotra.Tests/Fixtures/eval/anvil/` and `src/Snotra.Tests/Fixtures/eval/terp/`
- [x] 2.2 Add `src/Snotra.Tests/Fixtures/eval/README.md` with the copy date, the source URLs and the re-copy steps
- [x] 2.3 Write a failing test: the fixture loader returns two searchable sources `anvil` and `terp` whose page counts equal the entries in their `llms.txt`
- [x] 2.4 Implement the fixture loader (parse `llms.txt`, feed pages into `FakeDocSource`, build the library with `FakeLibrary.Build`) until 2.3 passes

## 3. Metrics

- [x] 3.1 Write failing tests for the metric arithmetic with hand-made ranks: hit@1 = 0.75 for ranks 1, 1, 1, none; hit@5 = 0.5 for ranks 1, 3, 6, none; MRR = 0.4375 for ranks 1, 2, 4, none
- [x] 3.2 Implement `QueryCategory` (`Unknown = 0`, `Keyword`, `NaturalLanguage`, `Paraphrase`, `CrossSource`), `GoldenTarget`, `GoldenQuery` and the metric calculation until 3.1 passes
- [x] 3.3 Write failing tests for rank resolution: target without heading matches any section of the page, target with heading matches only that section, no match within 10 results gives no rank
- [x] 3.4 Implement rank resolution over `SectionSearch.Terms` and `DocumentationLibrary.Search` with limit 10 until 3.3 passes

## 4. Golden set

- [x] 4.1 Write the golden set of 30 to 40 queries from the documentation content before running the evaluation: at least 5 per category, including `how to register an actor with backoff supervision` with targets terp `/akka/backoff.md` and `/akka/actor-registration.md`
- [x] 4.2 Add a test that every category has at least 5 queries and that every target's source, path and heading exist in the fixture; fix targets until it passes

## 5. Baseline

- [x] 5.1 Add the snapshot test that writes overall metrics, metrics per category and one line per query (category, rank or `-`, top result) with invariant-culture formatting
- [x] 5.2 Run it, review the received report, confirm the known miss has no rank within the top 5, and approve the `.verified.txt`
- [x] 5.3 Note the baseline numbers (hit@1, hit@5, MRR overall and per category) in the change summary for the follow-up ranking change

## 6. Validation

- [x] 6.1 `dotnet build src/snotra.slnx` with 0 warnings
- [x] 6.2 `dotnet format src/snotra.slnx --verify-no-changes`
- [x] 6.3 `dotnet run --project src/Snotra.Tests/Snotra.Tests.csproj` passes
- [x] 6.4 `dotnet slopwatch analyze -d . --fail-on warning` passes
- [x] 6.5 Confirm no production file under `src/Snotra/`, no `.editorconfig` and no package reference changed
