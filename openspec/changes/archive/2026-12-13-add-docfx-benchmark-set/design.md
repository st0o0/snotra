## Context

`benchmark/BENCHMARK-PLAN.md` holds 12 tasks on `anvil` and `terp`, three arm paragraphs, metrics, a decision rule and a report template. `.claude/skills/value-benchmark/skill.md` executes it. The 2026-12-13 run showed correctness level between `web` and `snotra` on those sources, which both serve `llms.txt` and markdown pages.

https://getakka.net is a DocFX site: `llms.txt` returns 404, `toc.json` and `articles/toc.json` exist. snotra supports it as kind `docfx` with markdown taken from the Akka.NET repository. The repository's `.snotra.json` lists only `anvil` and `terp`; the server reads it at start.

Anvil pages that apply: none, the change adds no C# code.

## Goals / Non-Goals

**Goals:**

- Measure the same three arms on a site without `llms.txt`.
- Keep the first run comparable: the `llms` set stays unchanged, task for task.
- Answer per task set whether snotra adds value.

**Non-Goals:**

- Benchmarking the `html` or `negotiated` kinds.
- Changing metrics, the decision rule or the grading method.
- Rerunning the `llms` set in this change.

## Decisions

### Task sets instead of one longer task list

Adding six Akka tasks to the existing twelve would blend two different situations into one verdict. The plan groups tasks into sets (`llms`: T01 to T12, `docfx`: D01 to D06), and summary and verdict are computed per set. The existing tasks, rubrics and arm paragraphs are not edited, so the first report stays valid for the `llms` set.

### Six tasks

A set has to be large enough to show a difference and small enough to write carefully: every criterion is checked against the page text. Six tasks with 3 to 4 criteria give about 20 criteria and 18 subject runs.

### Tasks rest on documented specifics

Akka.NET is widely known, so a model answers general questions from memory. Tasks ask for what memory gets wrong: default values, HOCON setting names, documented limits and rules of one specific page. At least 2 criteria per task are of that kind. Tasks are spread over different areas of the site (actors, streams, cluster, persistence, configuration, testing) so that navigation is part of the work.

### The `web` arm starts from the home page

For the `llms` set the `web` arm starts from `llms.txt`, the entry point the site offers to agents. getakka.net offers none, so the arm starts from `https://getakka.net/` and may fetch any URL under that host, including `toc.json` if the subject finds it. The raw GitHub markdown is not allowed in the `web` arm: it is not what the site publishes, and it is exactly the shortcut snotra's `docfx` kind takes.

### The `none` arm keeps the repository instructions

As in the `llms` set. `AGENTS.md` says nothing about Akka.NET internals, so the Hard rules check is trivial for this set and is recorded as such.

### The source goes into `.snotra.json`

The server takes its sources from the project file at start; there is no way to add a source to a running server. `akka` is added to the repository's `.snotra.json`. It stays there after the run: the benchmark needs it for every later run, and the repository works with Akka documentation through Terp.Akka.

### Skill argument for the set

`/value-benchmark [model] [set]` with `set` one of `llms`, `docfx`, `all` (default). Preflight checks only what the chosen sets need. Subject and grader prompts are unchanged; only the arm paragraphs and tasks come from the chosen set.

### Rubrics are written from the cached pages

`snotra refresh` mirrors the site first; rubrics are written from the cached markdown of the cited page, and each criterion is checked against that text. The task prompt does not name the page.

## Risks / Trade-offs

- [The model knows Akka.NET well, so `none` scores high and the arms do not separate] → Criteria on defaults and setting names; the `none` share is reported and is itself a finding.
- [WebFetch summarises HTML and may drop a default value] → That is the web arm as it exists; it is what the comparison is about.
- [The mirrored markdown (repository `dev` branch) differs from the published site] → Rubric criteria are taken from pages whose statement the task author also confirms on the live site for at least the default values; a mismatch found later is listed in the report.
- [Subjects use the `akr` MCP tools that are loaded in this environment] → The arm paragraphs forbid every tool outside the arm; violations are discarded as before, and the report counts them.
- [Six tasks are few] → Sample size stated next to the verdict; the set is extend-only.
- [The source bloats the project's snotra cache and search results for normal work] → About 150 pages; search is per source when a source is given. Remove the source again if it gets in the way.

## Open Questions

- Whether the `llms` set should be rerun on Sonnet for a second data point. Not part of this change.
