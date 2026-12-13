---
name: value-benchmark
description: Benchmark whether snotra adds value - 12 documentation-dependent tasks solved by isolated subagents in 3 arms (none, web, snotra), graded blind against fixed rubrics. Optional argument sets the subject model (haiku default, or sonnet). Results go to benchmark/BENCHMARK-RESULTS-<date>.md.
---

# snotra Value Benchmark Skill

Run the value benchmark. Read `benchmark/BENCHMARK-PLAN.md` first: it holds the tasks, rubrics, arm paragraphs, subject prompt, metrics, decision rule and report format. This skill only executes it. The orchestrator (you) never solves a task and never grades.

## Argument

`/value-benchmark [model]`

- No argument: subjects run on `haiku`.
- `sonnet`: subjects run on `sonnet`.
- Any other value: stop and tell the user only `haiku` and `sonnet` are accepted.

The grader always runs on `sonnet`. The report states the subject model.

## Important Rules

1. **Never edit `benchmark/BENCHMARK-PLAN.md`** during a run. It must be unchanged at the end.
2. **No task dropped or reworded** because of its result. All 12 tasks appear in the report.
3. **One fresh subagent per task and arm.** Never reuse a subagent (no SendMessage to a subject), never give one subagent two tasks.
4. **Blind grading.** The grader sees the rubric and shuffled answers under opaque ids. No arm name, no tool-call list, no token data.
5. **Metrics come from the harness**, not from the subject. The subject's own tool-call list is only for the arm check and the consistency check.
6. **The verdict comes only from the plan's decision rule.** Do not soften or reinterpret it.
7. Do not read documentation pages to help a subject or the grader. Do not solve tasks yourself.
8. Do not run `git commit`, `git add` or `git push`.

## Execution Flow

### S0: Preflight

Run the checks of the plan's Preflight section in order. On the first failure, **abort**: start no subject, write no report, and tell the user which check failed and why.

1. P1: load the snotra tools with `ToolSearch` query `+mcp__snotra`. If `mcp__snotra__list_pages`, `mcp__snotra__search_docs` or `mcp__snotra__read_page` is missing:

   > **Value benchmark aborted.** snotra is not configured as an MCP server in this session. P1 failed.

2. P2: call `list_pages()`. It must contain a `# anvil` header and a `# terp` header, each with at least 1 page.
3. P3: WebFetch `https://anvil.st0o0.net/llms.txt`. Non-empty text required.
4. P4: WebFetch `https://terp.noneedconcept.org/llms.txt`. Non-empty text required.
5. P5: read `benchmark/BENCHMARK-PLAN.md`. It must contain tasks T01 to T12 and the three arm paragraphs. Remember the date and a copy of its text (to confirm at the end that it is unchanged).

Then parse the plan: for each task keep the id, kind, prompt and rubric. Extract the three arm paragraphs and the subject prompt template verbatim.

### S1: Launch the subjects

One cell is one task in one arm: 12 tasks x 3 arms = 36 subjects for 1 run per cell. Each cell gets its own fresh subagent.

Build the subject prompt from the template:

```
You are solving one development task.

<ARM PARAGRAPH>

Task:
<TASK PROMPT>

Keep the answer short: code or a compact design, plus the facts the task asks for. Do not write files.

Reply in exactly this format and nothing else:

## Answer
<your answer>

## Tool calls
<one line per tool call you made: tool name and its main argument, for example "WebFetch https://anvil.st0o0.net/llms.txt". Write "none" if you made no tool calls.>
```

`<ARM PARAGRAPH>` is the verbatim paragraph of the plan for the cell's arm; `<TASK PROMPT>` is the verbatim prompt of the task. For one task the three prompts differ only in the arm paragraph. Do not add the rubric, the source pages or any hint.

Launch with the Agent tool:

```
Agent({
  name: "bench-<task id>-<arm>",
  subagent_type: "general-purpose",
  model: "<haiku | sonnet>",
  description: "Benchmark <task id> <arm>",
  prompt: <the subject prompt>
})
```

Start the subjects in parallel batches: all 3 arms of one task and several tasks in one message, for example 12 subjects per message (4 tasks x 3 arms), three messages in total. Wait for a batch to finish before the next one is needed; do not pass results between subjects.

For every finished subject record from the harness result (the usage data the Agent tool reports with the finished subagent):

- total tokens (`n/a` if not reported)
- tool-call count (`n/a` if not reported)
- the subject's reply: `## Answer` text and `## Tool calls` list

If a reply does not have exactly the two parts `## Answer` and `## Tool calls`, treat the text under `## Answer` (or the whole reply if there is no such heading) as the answer and the tool-call list as missing, and note it in the report.

### S2: Arm check

For every cell, compare the reported tool-call list with the arm, using the Arm check rules of the plan:

- arm `none`: list must be `none`.
- arm `web`: every call is `WebFetch` with a URL starting with `https://anvil.st0o0.net` or `https://terp.noneedconcept.org`.
- arm `snotra`: every call is `mcp__snotra__list_pages`, `mcp__snotra__search_docs` or `mcp__snotra__read_page`.
- any arm: no file read, repository search or local cache access.
- any arm: an attempted call to a tool outside the arm is a violation even when the harness denied it.
- arms `web` and `snotra`: one `ToolSearch` call that only loads the arm's own tools is allowed and counts towards the tool-call metric.

On a violation: **discard** the result, run the cell once more with a fresh subagent (same prompt), and record the discarded run (task, arm, violating call). If the repeat violates too, exclude the cell (no grading, left out of all sums and means) and record `excluded (arm violation)`.

Consistency check: compare the harness tool-call count with the number of lines in the reported list (a list `none` counts as 0). On a mismatch record it in the report; the harness count stays the metric. If the harness count is higher than the list shows and the extra calls cannot be ruled out as arm-compliant, treat the cell as a violation as above.

### S3: Blind grading

Per task (12 graders), after all cells of that task are settled. A grader is a fresh subagent on `sonnet`; run the 12 graders in parallel in one message.

For each task:

1. Collect the answers of its graded cells (normally 3: none, web, snotra).
2. Assign each answer an opaque id (`A`, `B`, `C`, ...) in a random order. Keep the mapping id to arm private. Do not use ids that reveal order or arm.
3. Remove everything but the `## Answer` text: no arm paragraph, no tool-call list, no token data.
4. Launch the grader with this prompt:

```
You grade answers to one development task against a fixed rubric. Judge each criterion only from the text of the answer. Do not use tools. Do not look up documentation. Do not grade quality in general; grade only the criteria.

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
6. Only now map ids back to arms.

Keep the full grader output per task for the report appendix.

### S4: Compute

From the mapped grades and harness data compute, per the plan's Metrics and Decision rule sections:

- per cell: criteria met / criteria total, tokens, tool calls
- per arm: criteria met (sum and share), mean tokens, mean tool calls (cells with `n/a` excluded per metric, counts of exclusions kept), mean tokens minus the `none` arm's mean
- the two verdicts, derived only from the decision rule

### S5: Report

Write `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md` (today's date) in the format of the plan's Report format section:

- run parameters (subject model, grader model, tasks, runs per cell, cells run, discarded, excluded)
- verdict table with the sample size (model, number of tasks, runs per cell) next to each verdict
- per-arm summary
- per-task table with all 12 tasks and the three metrics per arm
- list of discarded, excluded and `n/a` cells, tool-call count mismatches and reply-format problems
- appendix with the grader output per task (rubric, grades with reasons, per answer, arm named after mapping)

If the file already exists, do not overwrite it: append `-2`, `-3`, ... before `.md`.

Finally re-read `benchmark/BENCHMARK-PLAN.md` and confirm it is unchanged from S0. If it changed, say so prominently in the report.

End with one line to the user:

`Value benchmark complete: <model>, 12 tasks, 1 run per cell. snotra vs web: <verdict>. snotra vs none: <verdict>. Report: benchmark/BENCHMARK-RESULTS-<date>.md`
