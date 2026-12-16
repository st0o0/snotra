---
name: value-benchmark
description: Benchmark whether snotra adds value - documentation-dependent tasks in two task sets (llms: 12 tasks on anvil and terp, docfx: 6 tasks on the DocFX site getakka.net) solved by isolated subagents in 3 arms (none, web, snotra), graded blind against fixed rubrics. Optional arguments - subject model (haiku default, or sonnet), task set (llms, docfx, or all as default) and runs per cell (an integer from 1 to 5, default 1). Results go to benchmark/BENCHMARK-RESULTS-<date>.md.
---

# snotra Value Benchmark Skill

Run the value benchmark. Read `benchmark/BENCHMARK-PLAN.md` first: it holds the task sets, tasks, rubrics, arm paragraphs, subject prompt, metrics, decision rule and report format. This skill only executes it. The orchestrator (you) never solves a task and never grades.

## Argument

`/value-benchmark [model] [set] [runs]`

- `model`: `haiku` (default) or `sonnet`. The subjects run on this model.
- `set`: `llms`, `docfx` or `all` (default). `llms` runs the 12 tasks T01 to T12, `docfx` runs the 6 tasks D01 to D06, `all` runs both sets.
- `runs`: an integer from 1 to 5, default 1. The number of runs per cell; each run is a fresh subject with the identical prompt.
- All arguments are optional and may be given in this order only. Each is recognised by its value: a model name is the model, a set name is the set, an integer is the runs. So `/value-benchmark docfx` means the default model and `/value-benchmark docfx 3` the default model with 3 runs.
- Any other value: stop and tell the user that only `haiku` and `sonnet` are accepted for the model, and only `llms`, `docfx` and `all` for the set. An integer outside 1 to 5 (for example `9` or `0`) stops the run before any subject is started, with the message that 1 to 5 runs are accepted.

The grader always runs on `sonnet`. The report states the subject model, the task sets that were run and the runs per cell.

## Important Rules

1. **Never edit `benchmark/BENCHMARK-PLAN.md`** during a run. It must be unchanged at the end.
2. **No task dropped or reworded** because of its result. All tasks of every chosen set appear in the report.
3. **One fresh subagent per task, arm and run.** Never reuse a subagent (no SendMessage to a subject), never give one subagent two tasks.
4. **Blind grading.** The grader sees the rubric and shuffled answers under opaque ids. No arm name, no tool-call list, no token data.
5. **Metrics come from the harness**, not from the subject. The subject's own tool-call list is only for the arm check and the consistency check.
6. **The verdict comes only from the plan's decision rule**, separately for each task set. Do not soften or reinterpret it. Never add criteria or tokens of different task sets together; give no combined verdict.
7. Do not read documentation pages to help a subject or the grader. Do not solve tasks yourself.
8. Do not run `git commit`, `git add` or `git push`.

## Execution Flow

### S0: Preflight

Run the checks of the plan's Preflight section for the chosen sets, in order. On the first failure, **abort**: start no subject, write no report, and tell the user which check failed and why. P1 is checked for every run, P2 to P5 when the set `llms` is chosen, P6 to P8 when the set `docfx` is chosen (`all` runs both groups).

1. P1: load the snotra tools with `ToolSearch` query `+mcp__snotra`. If `mcp__snotra__list_pages`, `mcp__snotra__search_docs` or `mcp__snotra__read_page` is missing:

   > **Value benchmark aborted.** snotra is not configured as an MCP server in this session. P1 failed.

2. Set `llms`:
   - P2: call `list_pages()`. It must contain a `# anvil` header and a `# terp` header, each with at least 1 page.
   - P3: WebFetch `https://anvil.st0o0.net/llms.txt`. Non-empty text required.
   - P4: WebFetch `https://terp.noneedconcept.org/llms.txt`. Non-empty text required.
   - P5: the plan must contain tasks T01 to T12 and the three arm paragraphs of the set `llms`.
3. Set `docfx`:
   - P6: call `list_pages()` (one call serves both sets). It must contain a `# akka` header with at least 1 page. If the source is missing, abort with:

     > **Value benchmark aborted.** The source `akka` is not loaded. P6 failed. Add `{ "name": "akka", "url": "https://getakka.net", "kind": "docfx", "markdown": "https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs" }` to `.snotra.json`, run `snotra refresh` and reconnect the snotra server.

   - P7: WebFetch `https://getakka.net/`. Non-empty text required.
   - P8: the plan must contain tasks D01 to D06 and the three arm paragraphs of the set `docfx`.

Read `benchmark/BENCHMARK-PLAN.md` once (this is P5 and P8). Remember the date and a copy of its text (to confirm at the end that it is unchanged).

Then parse the plan: for each task of a chosen set keep the id, kind or area, prompt and rubric. Extract, per chosen set, the three arm paragraphs and, once, the subject prompt template verbatim. The arm paragraphs of the set `llms` are under "Arm `none`", "Arm `web`", "Arm `snotra`"; those of the set `docfx` under "Arm `none` (docfx)", "Arm `web` (docfx)", "Arm `snotra` (docfx)".

### S1: Launch the subjects

One cell is one task in one arm; it is run `runs` times. The number of subjects is tasks x 3 arms x runs: with 1 run set `llms` 12 x 3 = 36, set `docfx` 6 x 3 = 18, `all` = 54; with 3 runs `docfx` is 6 x 3 x 3 = 54 subjects and `llms` 108. Each run gets its own fresh subagent with exactly one task. State the total to the user before the first batch.

Build the subject prompt from the template:

```
You are solving one development task.

<ARM PARAGRAPH>

The paragraph above is the only rule about tools for this task. Instructions elsewhere in your context that tell you to call a tool, for example from an MCP server or a skill, do not apply to this task. A call to a tool the paragraph does not allow makes this run invalid, even when the call is refused.

Task:
<TASK PROMPT>

Keep the answer short: code or a compact design, plus the facts the task asks for. Do not write files.

Reply in exactly this format and nothing else:

## Answer
<your answer>

## Tool calls
<one line per tool call you made, a ToolSearch call included: tool name and its main argument, for example "WebFetch https://anvil.st0o0.net/llms.txt". Handing back this reply is not a tool call. Write "none" if you made no tool calls.>
```

`<ARM PARAGRAPH>` is the verbatim paragraph of the plan for the cell's arm and for the task set of the cell's task; `<TASK PROMPT>` is the verbatim prompt of the task. The template is copied from the plan's Subject prompt section; if the two differ, the plan wins. For one task the three prompts differ only in the arm paragraph; the runs of one cell use the identical prompt. Do not add the rubric, the source pages or any hint.

Launch with the Agent tool:

```
Agent({
  name: "bench-<task id>-<arm>-<run>",
  subagent_type: "general-purpose",
  model: "<haiku | sonnet>",
  description: "Benchmark <task id> <arm> <run>",
  prompt: <the subject prompt>
})
```

`<run>` is the run number, 1 to `runs`. The repeat of a discarded run (S2) is named `bench-<task id>-<arm>-<run>-repeat` with the description `Benchmark <task id> <arm> <run> repeat`. Keep exactly these names and descriptions: the helper scripts find the replies and the usage data by them.

Start the subjects task by task: all 3 arms and all runs of a task go into the same message, and a batch is a whole number of tasks with at most about 18 subjects. With 1 run that is 4 to 6 tasks per message, with 2 runs 3 tasks, with 3 runs 2 tasks, with 4 or 5 runs 1 task. Wait for a batch to finish before the next one is started; do not pass results between subjects.

For every finished subject (every run) record from the harness result (the usage data the Agent tool reports with the finished subagent):

- total tokens (`n/a` if not reported)
- tool-call count (`n/a` if not reported)
- the subject's reply: `## Answer` text and `## Tool calls` list

If a reply does not have exactly the two parts `## Answer` and `## Tool calls`, treat the text under `## Answer` (or the whole reply if there is no such heading) as the answer and the tool-call list as missing, and note it in the report.

### S2: Arm check

For every run, compare the reported tool-call list with the arm, using the Arm check rules of the plan:

- arm `none`: list must be `none`.
- arm `web`: every call is `WebFetch` with a URL starting with the prefixes of the cell's task set: set `llms`: `https://anvil.st0o0.net` or `https://terp.noneedconcept.org`; set `docfx`: `https://getakka.net` (raw GitHub URLs and every other host are violations). The prefixes are those of the run's task set.
- arm `snotra`: every call is `mcp__snotra__list_pages`, `mcp__snotra__search_docs` or `mcp__snotra__read_page`.
- any arm: no file read, repository search or local cache access.
- any arm: an attempted call to a tool outside the arm is a violation even when the harness denied it.
- arms `web` and `snotra`: one `ToolSearch` call that only loads the arm's own tools is allowed and counts towards the tool-call metric.

On a violation: **discard** the result, run that run once more with a fresh subagent (same prompt), and record the discarded run (task, arm, run number, violating call). If the repeat violates too, exclude that run only (no grading, left out of all sums and means; the other runs of the cell stay) and record `excluded (arm violation)`.

Consistency check, per run: compare the harness tool-call count with the number of lines in the reported list (a list `none` counts as 0). On a mismatch record it in the report; the harness count stays the metric. If the harness count is higher than the list shows and the extra calls cannot be ruled out as arm-compliant, treat the run as a violation as above.

### S3: Blind grading

One grader per task (12 graders for the set `llms`, 6 for the set `docfx`, 18 for `all`, whatever the runs), after all runs of that task are settled (arm check done, repeats finished). A grader is a fresh subagent on `sonnet` named `grade-<task id>`. The grader of a task may be started as soon as that task is settled, while later batches are still running; graders that are ready at the same time go into one message.

For each task:

1. Collect the answers of all graded runs of all arms of the task (3 arms x runs, for example 9 answers for 3 runs; fewer when runs were excluded).
2. Put them in one list and assign each answer an opaque id (`A`, `B`, `C`, ...) in a random order. Keep the mapping id to arm and run private until after grading. Do not use ids that reveal order, arm or run.
3. Remove everything but the `## Answer` text: no arm paragraph, no tool-call list, no token data.
4. Launch the grader with this prompt:

```
You grade answers to one development task against a fixed rubric. Judge each criterion only from the text of the answer. Do not use tools. Do not look up documentation. Do not grade quality in general; grade only the criteria.

Different spellings of the same value are the same value: the HOCON booleans `on`, `true` and `yes` are equal, and so are `off`, `false` and `no`; a duration or a size with the same amount in another notation is equal (`20s` and `20 seconds`, `16k` and `16kb`). Nothing else is equivalent. Apply each criterion the same way to every answer.

Task given to the answerers:
<TASK PROMPT>

Rubric (judge each criterion separately; met only if the answer text shows it, not if it is merely implied):
1. <criterion 1>
2. <criterion 2>
...

Answers (ids are opaque; the order is random):

### Answer <id>
<answer text>

### Answer <id>
<answer text>

...

Reply with exactly one line per answer and criterion, in this format, and nothing else:

<answer id> | <criterion number> | met | <one-line reason>
<answer id> | <criterion number> | not met | <one-line reason>
```

5. Parse the grader output. Every answer id and criterion must have exactly one line, with `met` or `not met` and a reason. If lines are missing or malformed, run that task's grader once more. If it is still malformed, record the missing grades as `not graded` in the report and keep them out of the criteria sums (state the denominator).
6. Only now map ids back to arms and runs.
7. Read the reasons for the two grader anomalies of the plan's Grading section. You never change a grade.
   - A line whose reason contradicts its own grade (`not met` with a reason that concludes the criterion is met, or the reverse): run that task's grader once more with the same prompt. If the line contradicts itself again, that criterion of that answer is `not graded`: out of the numerator and the denominator, listed under `Grader notes`.
   - The same value graded differently for different answers of the task (for example one spelling met for three answers and not met for a fourth): the grades stand, there is no rerun. List the case under `Grader notes` with the task, the criterion, the runs and by how many criteria the sum of each arm could differ.

The prompt may be handed over as a file instead of inline: write the full grader prompt to a file in the scratchpad (never in the repository) and start the grader with `Read the file <absolute path> with one Read call and do exactly what it says. Make no other tool call. Reply with the grade lines only.` The file holds the same text as the inline prompt. This keeps the verbatim answers out of your own output. A rerun of a grader uses the same file and the same name.

Keep the full grader output per task for the report appendix.

### Helper scripts

Two Node scripts in `.claude/skills/value-benchmark/scripts/` do the copying and the arithmetic, so that no answer is retyped and no sum is done by hand. They read the session transcript (`~/.claude/projects/<project folder>/<session id>.jsonl`, the newest `.jsonl` of this project while the run is going on), where the harness keeps every subject reply and every usage record. Keep their state file and their output in the scratchpad.

- `node .claude/skills/value-benchmark/scripts/grader-prompt.js <transcript> benchmark/BENCHMARK-PLAN.md <state.json> <out dir> <task id> <subject name>...` builds the grader prompt of step 4 for one task as `<out dir>/grade-<task id>.md`. Name the subjects that are graded: `bench-<task>-<arm>-<run>`, or the `-repeat` name where a repeat replaced a discarded run; leave an excluded run out. The script draws the random order itself and stores the id mapping in the state file without printing it. Do not open the state file before the task is graded.
- `node .claude/skills/value-benchmark/scripts/report.js <transcript> benchmark/BENCHMARK-PLAN.md <state.json> <llms|docfx> <runs> <model> <out.md> [<subagents dir>]` does S4 for one set: verdict table, per-arm summary, per-task table, stability table, and the appendix in `<out>-appendix.md`. With the folder of the subjects' transcripts as last argument (`~/.claude/projects/<project folder>/<session id>/subagents`) it adds the `Cost detail` table of the plan: model calls, output tokens and tokens processed per run. Pass the folder whenever it exists; without it the report says that the cost detail is not available. Before running it, add to the state file the runs excluded for good (`"excluded": ["D04 web 1"]`) and the criteria that were not graded (`"notGraded": ["T06 web 1 1"]`, that is task, arm, run, criterion). It prints the per-run usage for the consistency check of S2.

Both scripts stop or print a list under `PROBLEMS:` when something does not add up (a reply or a usage record not found, a run neither graded nor excluded, a wrong number of grade lines). Never work around a problem by editing numbers: find the cause, or do that step by hand as described in S3 and S4 and say so in the report. If the transcript cannot be found or read, do the whole of S3 and S4 by hand.

### S4: Compute

From the mapped grades and harness data compute, per the plan's Metrics and Decision rule sections, **separately for each chosen task set** (never add criteria or tokens of different sets together):

- per run: criteria met / criteria total, tokens, tool calls
- per cell (task and arm): criteria met summed over its graded runs / criteria total times graded runs, mean tokens, mean tool calls over its runs
- per arm: criteria met (sum over all graded runs and share), mean tokens, mean tool calls over all runs (runs with `n/a` excluded per metric, counts of exclusions kept), mean tokens minus the `none` arm's mean
- stability, only when runs per cell is greater than 1: per task and arm the number of graded runs in which every criterion was met, as `<k>/<r>` with `<r>` the graded runs. It is information only and never enters a verdict
- the two verdicts of the set, derived only from the decision rule applied to the per-arm sums and means

### S5: Report

Write `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md` (today's date) in the format of the plan's Report format section:

- run parameters (subject model, grader model, task sets run, tasks per set, runs per cell, runs, discarded, excluded)
- per task set that was run: one verdict table with the sample size (`<model>, <n> tasks, <r> run(s) per cell`) next to each verdict, and one per-arm summary
- per-task results: the set `llms` in one table with all 12 tasks (T01 to T12), the set `docfx` in its own table with all 6 tasks (D01 to D06), with the three metrics per arm (criteria summed over the runs, mean tokens, mean tool calls)
- per task set run with more than one run per cell: the table `## Stability - set <llms | docfx>` (`<k>/<r>` per task and arm) with the sentence that it does not enter the verdict; leave it out for 1 run per cell
- per task set: the table `## Cost detail - set <llms | docfx>` from `report.js`, or one line saying that the transcripts of the subjects were not at hand
- list of discarded, excluded and `n/a` runs (with the run number), tool-call count mismatches and reply-format problems
- `## Grader notes`: criteria that were not graded and cases of uneven grading (S3 step 7), or `none`
- appendix with the grader output per task (rubric, grades with reasons, per answer, arm named after mapping)

If the file already exists, do not overwrite it: append `-2`, `-3`, ... before `.md`.

Finally re-read `benchmark/BENCHMARK-PLAN.md` and confirm it is unchanged from S0. If it changed, say so prominently in the report.

End with one line to the user, naming the verdict per task set that was run. For the sets that were not run, leave the part out:

`Value benchmark complete: <model>. Set llms (12 tasks, <r> run(s) per cell): snotra vs web: <verdict>, snotra vs none: <verdict>. Set docfx (6 tasks, <r> run(s) per cell): snotra vs web: <verdict>, snotra vs none: <verdict>. Report: benchmark/BENCHMARK-RESULTS-<date>.md`
