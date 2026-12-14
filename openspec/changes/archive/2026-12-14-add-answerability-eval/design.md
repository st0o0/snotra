## Context

`retrieval-eval` measures whether the right page or section ranks high. The LLM benchmark measures whether an agent answers a task better with snotra. Between them sits an unmeasured question: starting from the task text alone, do the tools deliver the facts the task needs, in few calls and with less text than whole pages? This change measures it without a model, as xUnit tests on the frozen `anvil` and `terp` fixture.

## Goals / Non-Goals

**Goals**
- Catch regressions in ranking, search output and section reading that hide a needed fact from the agent or inflate the text it must read.
- Run offline and deterministically in the normal test run.

**Non-Goals**
- Judge whether a model answers correctly. The LLM benchmark stays the measure for that.
- Tune production ranking. This change only measures.

## Decisions

- **Facts, not answers.** A task is a prompt plus facts: literal strings an answer needs, each tied to a fixture page, derived from the rubric criteria of `benchmark/BENCHMARK-PLAN.md`. A fact is found when its literal occurs (whitespace-normalised, ordinal) in the text the agent retrieved. Alternative: a fuzzy or semantic match; rejected, it would not be deterministic or reviewable.
- **Data check separate from retrieval.** A test proves every literal occurs on its page, so a failing fact is either bad data (caught there) or lost retrieval.
- **Scripted agent drives the real tools.** One `search_docs` over all sources with the prompt as query and the tool's limit of 5; the `Read:` lines of its output name the pages and headings; the first 2 pages are read through `ReadPageTools` with exactly those arguments. A change to the tool output or to heading selection therefore changes the result. Alternative: re-implement grouping and heading choice in the test; rejected, it would drift from the tools. The constants (limit, pages read) live in one class.
- **Baseline is a lower bound for whole-page fetching.** `llms.txt` of every source a task's facts come from plus the full text of every page the facts come from, assuming the agent picks the right pages at once.
- **Characters, line endings normalised.** Counts use `\n` line endings so the snapshot is identical on every platform.
- **Report as Verify snapshot, floors as tests**, as in `RetrievalBaselineTests`. Floors are set from the measured values.

## Risks / Trade-offs

- [Literal facts reward verbatim text and cannot judge paraphrase] -> acceptable: the benchmark is the judge of answers; this eval guards delivery.
- [A re-copy of the fixture can invalidate literals] -> the data check names the missing fact; the fixture README says to re-check.
- [The task set is small (12 tasks)] -> it mirrors the benchmark tasks, so both measure the same needs.

## Open Questions

None.
