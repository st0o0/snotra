## 1. Source

- [x] 1.1 Add `{ "name": "akka", "url": "https://getakka.net", "kind": "docfx", "markdown": "https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs" }` to `.snotra.json`
- [x] 1.2 Run `snotra refresh` and confirm the `akka` source is mirrored (page count, no failed pages in the refresh result)

## 2. Benchmark plan

- [x] 2.1 Restructure `benchmark/BENCHMARK-PLAN.md` into task sets without changing the text of T01 to T12, their rubrics or the existing arm paragraphs: set `llms` (existing) and set `docfx` (new)
- [x] 2.2 Write 6 tasks D01 to D06 on `akka` pages from different areas of the site, each with prompt, source page and a rubric of 3 to 4 criteria taken literally from the cached page; at least 2 criteria per task are a default value, a setting name or a documented limit
- [x] 2.3 Confirm the default values and setting names used in the rubrics on the live site (https://getakka.net) and replace any criterion the live page does not support
- [x] 2.4 Write the three arm paragraphs of the `docfx` set (`web`: WebFetch only under `https://getakka.net`, starting from `https://getakka.net/`, with the same ToolSearch loading allowance)
- [x] 2.5 Extend preflight (source `akka` loaded, `https://getakka.net/` reachable), the decision rule and the report template to one summary and one verdict per task set

## 3. Skill

- [x] 3.1 Add the task-set argument (`llms`, `docfx`, `all`; default `all`) and per-set preflight to `.claude/skills/value-benchmark/skill.md`
- [x] 3.2 Update subject counts, batching, computation and report steps to work per task set

## 4. Validate

- [x] 4.1 Check plan and skill against the delta specs of this change
- [x] 4.2 Confirm T01 to T12, their rubrics and the three existing arm paragraphs are byte-identical to the previous plan
- [x] 4.3 Confirm no file under `src/` changed

## 5. Run

- [x] 5.1 After the snotra server has been reconnected with the `akka` source, run the `docfx` set on Haiku (18 subjects, 6 graders) and write `benchmark/BENCHMARK-RESULTS-<date>.md`
- [x] 5.2 Record the result of the `docfx` set in the notes below

## Notes

Run of 2026-12-13, Haiku, set `docfx`, 6 tasks, 1 run per cell. Report: `benchmark/BENCHMARK-RESULTS-2026-12-13-2.md` (the name without `-2` holds the `llms` run of the same day).

| Arm | Criteria met | Mean tokens | Mean tool calls |
|-----|--------------|-------------|-----------------|
| none | 15/24 (62.5%) | 54013 | 0.00 |
| web | 20/24 (83.3%) | 66048 | 4.67 |
| snotra | 24/24 (100.0%) | 68376 | 4.50 |

- Verdict: snotra vs web "adds value", snotra vs none "adds value".
- The 4 criteria between `web` and `snotra` are all D06: the `web` subject did not find `/articles/remoting/performance.html` from the home page. On the other five tasks both arms met every criterion and `snotra` used about 2300 more tokens per task than `web`.
- No arm violation, no excluded cell. One tool-call count mismatch (D01 `web`: harness 4, list 3).
- The plan was unchanged by the run (SHA-1 `5c56b1f334285f91a7021cac2716e07693fbe2e0`).
- Task 1.2: `snotra refresh` reported `akka: fetched`; the server lists 141 pages for the source, and the six cited page paths are among them.
