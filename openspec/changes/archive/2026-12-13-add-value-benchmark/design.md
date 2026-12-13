## Context

The repository already has one agent-driven check: the `/e2e-test` skill with `e2e/E2E-TEST-PLAN.md`, where the main agent orchestrates Haiku subagents and writes a dated results file. It verifies tool contracts. The value benchmark reuses that shape (plan document, skill, dated report) for a different question: does an agent with snotra produce better or cheaper results than an agent without it.

`add-retrieval-eval` measures ranking in isolation and deterministically. This change measures the end-to-end effect on an agent and is not deterministic.

Anvil pages that apply: none for C#, because the change adds no code. The task rubrics quote Anvil and Terp pages; the plan cites the page each rubric comes from so it can be checked against the documentation.

## Goals / Non-Goals

**Goals:**

- A repeatable comparison of three arms on the same tasks with three metrics: rubric criteria met, tokens, tool calls.
- A verdict that follows from a rule written down before the first run.
- A design that does not let the arm leak into grading.

**Non-Goals:**

- Statistical significance. With 12 tasks and one run per cell the result is indicative, and the report says so.
- Comparing against other documentation MCP servers.
- Benchmarking source kinds other than `llms` (the project's `.snotra.json` loads only `anvil` and `terp`).
- Running in CI or on a schedule.

## Decisions

### One subagent per task and arm

Each of the 36 cells gets a fresh subagent with one task. Documentation read for one task cannot help another, and the token count of a cell belongs to that task alone. Subjects are started in parallel batches (one task across its three arms, several tasks per message).

Alternative considered: one subagent per arm that solves all 12 tasks. Cheaper, but later tasks profit from pages already in context and tokens cannot be attributed.

### Tasks target details that are not in `AGENTS.md`

Every subagent in this repository starts with `AGENTS.md`, whose `Hard rules` repeat the most-violated Anvil rules. A task about `Unknown = 0` would be solved by all three arms and measure nothing. Tasks therefore ask for details that stand only on the documentation pages: Terp defaults (for example `minBackoff` 3 seconds), which backoff helper fits which actor, the shape of a startup gate, the structure of a validator with `ValidationFailures`, message naming rules, and similar.

### Arm restriction by prompt, checked afterwards

The Agent tool cannot remove tools from a general-purpose subagent, so the arm is stated in the prompt ("you may use only ...") and each subject returns the list of tool calls it made. A call outside the arm discards the run and the cell is repeated once; the report lists it.

Alternative considered: dedicated agent types with restricted tool lists per arm. Cleaner, but it adds three agent definitions to maintain; revisit if violations turn out to be common.

### Tokens and tool calls from the Agent tool's usage data

The subject's own count would be a guess. The usage block the harness returns with each finished subagent is the measurement. All arms carry the same fixed overhead (system prompt, `AGENTS.md`), so the report also shows each arm's mean minus the `none` arm's mean as the cost of documentation access. If usage data is missing for a cell it is recorded as `n/a` and excluded from the mean.

### Blind grading by a separate grader subagent

The orchestrator knows the arm of every answer, so it does not grade. Per task it hands the rubric and the three answers, shuffled and under opaque ids, to a grader subagent (Sonnet), which returns met or not met per criterion with a one-line reason. The orchestrator maps ids back to arms afterwards. Rubric criteria are concrete properties (a method name, a value, a structure) to keep grader judgement small.

### Subjects default to Haiku

A weaker subject depends more on documentation, which makes the arms easier to tell apart, and 36 runs stay cheap. The skill takes the model as an argument (`/value-benchmark sonnet`) so the same plan can be run on Sonnet; each report states its model.

### Decision rule in the plan

The verdict over the `web` arm is "adds value" when snotra meets more criteria, or the same number with fewer mean tokens; otherwise "no measured value". The same rule applies over the `none` arm with criteria only, since `none` always uses the fewest tokens. Writing the rule first prevents picking the flattering metric afterwards.

### Files

`benchmark/BENCHMARK-PLAN.md`, `.claude/skills/value-benchmark/skill.md`, results in `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md`, parallel to `e2e/`.

## Risks / Trade-offs

- [One run per cell is noisy] → The report states the sample size next to the verdict; the skill can be run again and on a second model. A `runs` parameter is left out until the first results show it is needed.
- [The task author knows snotra and may write tasks that favour it] → Tasks are derived from documentation pages, not from search results, and the plan is fixed before the first run; tasks are never dropped or reworded because of a result.
- [Subjects ignore the arm restriction] → Tool-call list is checked, violating runs are discarded and repeated once, and the report counts them.
- [Subjects misreport their tool calls] → The harness tool-call count is compared with the length of the reported list; a mismatch is listed in the report.
- [The `web` arm depends on the sites being reachable] → Preflight fetches both `llms.txt` files and aborts before any subject starts.
- [The model already knows the documented conventions from training] → That is what the `none` arm measures; it is a result, not a defect.
- [Grader errors] → Concrete criteria, a required reason per grade, and the full grader output is kept in the report appendix for spot checks.

## Open Questions

- Whether the Agent tool's usage data is reliably present for every subagent in this harness. The first run answers it; the `n/a` path covers the gap.
