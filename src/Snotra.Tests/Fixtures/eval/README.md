# Retrieval evaluation fixture

Frozen copy of two documentation sources, read by the retrieval evaluation in `Eval/` instead of the
local cache or the network. The evaluation measures ranking, not content freshness.

- Copied on: 2026-12-13
- `anvil/`: https://anvil.st0o0.net (`llms.txt` and the page markdown under `pages/`)
- `terp/`: https://terp.noneedconcept.org (`llms.txt` and the page markdown under `pages/`)

The layout is the one the snotra cache uses: `<source>/llms.txt` and `<source>/pages/<path>`.
Cache metadata (`meta.json`) and `llms-full.txt` are not copied.

## Re-copy

1. Run `snotra refresh` so `~/.snotra/sources` holds current content.
2. Replace `anvil/` with `llms.txt` and `pages/` from `~/.snotra/sources/anvil.st0o0.net/`.
3. Replace `terp/` with `llms.txt` and `pages/` from `~/.snotra/sources/terp.noneedconcept.org/`.
4. Update the copy date above and the expected page counts in `Eval/EvalFixtureTests.cs`.
5. Run the tests: `AnswerTasksTests` names every fact literal a changed page no longer contains (fix the literal to the new spelling of the same statement). Review the diff of the retrieval and answerability snapshots and approve them. Commit the re-copy on its own.

## Answerability evaluation

`Eval/AnswerabilityBaselineTests` answers, without a model: starting from the task text alone, do the snotra tools deliver
the facts the task needs, in few calls, and with less text than fetching whole pages?

- 12 tasks (`Eval/AnswerTasks.cs`), one per task T01 to T12 of the `llms` set in `benchmark/BENCHMARK-PLAN.md`. Each has the
  prompt and facts: literals a correct answer needs, copied from the fixture page that states them.
- A scripted agent makes one `search_docs` call with the prompt (limit 6), then reads the hit sections of the first 2 pages with
  `read_page`, using the arguments of the `Read:` lines of the search output. It runs the real tool classes.
- Per task: facts found in the retrieved text, whether all were found (answerable), characters retrieved and the characters
  of the whole-page baseline (the `llms.txt` of the task's sources plus every page its facts come from, a lower bound for an
  agent that fetches whole files).

The 6 tasks D01 to D06 of the `docfx` set (`AnswerTasks.Docfx`) run the same way against their own fixture,
`Fixtures/eval-docfx/akka`: the mirrored markdown of the seven Akka.NET articles the set cites (copied on 2026-12-16 from
`~/.snotra/sources/getakka.net/pages`, Apache-2.0, paths ending in `.md`) and an `llms.txt` written for the fixture, because
the site publishes none. The akka pages are kept apart so that their sections do not enter the ranking of the anvil and terp
evaluation. With seven pages the search is easy there; this part measures how much text the reads return. Its snapshot is
`Eval/AnswerabilityBaselineTests.The_docfx_report_matches_the_approved_answerability.verified.txt`.

It measures whether the facts reach the agent and at what cost. It does not measure whether a model then answers correctly;
the LLM benchmark stays the measure for that.

Approve a changed snapshot after reviewing the diff of `Eval/AnswerabilityBaselineTests.The_baseline_report_matches_the_approved_answerability.verified.txt`:
replace the `.verified.txt` file with the `.received.txt` file next to it and delete the `.received.txt`. A task or fact is never
edited because it fails; a lost fact is a finding about ranking, output or reading.

`AnswerTasksTests` checks that every fact literal occurs on its page. After a re-copy of the fixture (see above) it names the facts
a changed page no longer contains; fix the literal to the new spelling of the same statement.

## Search-only measure

`Eval/SearchOnlyBaselineTests` answers a narrower question: what do the search results alone show? `Eval/AgentQueries.cs`
holds, for each of the 18 tasks, the queries a model wrote for it: every distinct query of the first run of the task in the
`snotra` arm of the value benchmark with Haiku (set `llms` on 2026-12-14, set `docfx` on 2026-12-15), verbatim. They are run
through `search_docs` with no read, and the facts of the task that occur in the outputs are counted. The scripted agent above
searches with the whole task prompt, which is not how an agent asks; these queries are. They are a sample (one model, one run
per task) and are never edited because of a result. Approve a changed snapshot the same way as above.
