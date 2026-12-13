## Why

The first value benchmark run (2026-12-13, Haiku, 12 tasks) put snotra level with plain web fetching on correctness: 43/44 against 39/40 criteria, with fewer tool calls and slightly fewer tokens. Both benchmark sources, `anvil` and `terp`, publish an `llms.txt` with markdown pages, which is the case where fetching over the web is cheapest. snotra's claim to add value rests on sites that do not: there an agent has to navigate HTML, while snotra serves the same site as indexed markdown sections. No test measures that case.

## What Changes

- Add `akka` (https://getakka.net, kind `docfx`, markdown from the Akka.NET repository) to the project's `.snotra.json`. The site has no `llms.txt`.
- Split the benchmark plan into task sets: the existing 12 tasks become the set `llms`; a new set `docfx` adds 6 tasks whose answers stand on getakka.net pages.
- Define the arms for the `docfx` set: `none`, `web` (WebFetch on https://getakka.net starting from the home page) and `snotra`.
- Report per-arm summary and verdict per task set, and keep the sets apart in the report.
- Let the skill run one set or all: `/value-benchmark [model] [set]`.
- Run the `docfx` set once and commit the report.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `value-benchmark-plan`: tasks are grouped into task sets; a `docfx` set with its own source and arm paragraphs is added; summary and verdict are per set.
- `value-benchmark-skill`: a task-set argument, preflight checks per set, and subject counts per set.

## Impact

- `.snotra.json`: one more source; `snotra refresh` mirrors about 150 Akka.NET pages into the local cache.
- `benchmark/BENCHMARK-PLAN.md`, `.claude/skills/value-benchmark/skill.md`: extended.
- `benchmark/BENCHMARK-RESULTS-<date>.md`: one new report.
- A running snotra MCP server has to be restarted to load the new source.
- No C# code changes.
