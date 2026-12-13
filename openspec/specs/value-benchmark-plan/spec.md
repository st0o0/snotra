# value-benchmark-plan Specification

## Purpose
TBD - created by archiving change add-value-benchmark. Update Purpose after archive.
## Requirements
### Requirement: Benchmark plan document
The repository SHALL contain `benchmark/BENCHMARK-PLAN.md` that defines the tasks, rubrics, arms, metrics, decision rule and report format of the value benchmark.

#### Scenario: Plan is complete
- **WHEN** the plan is read
- **THEN** it contains sections for preflight, tasks, arms, metrics, decision rule and report format

### Requirement: Task set
The plan SHALL define 12 tasks. Each task SHALL have an id, a prompt that asks for a short code or design answer, the documentation page that holds the answer, and a rubric of 2 to 4 criteria that can each be judged met or not met from the answer text alone.

#### Scenario: Tasks cover both sources
- **WHEN** the task set is inspected
- **THEN** at least 4 tasks depend on `anvil` pages, at least 4 on `terp` pages and at least 2 on both

#### Scenario: Tasks are not answerable from the repository instructions
- **WHEN** a task is checked against the `Hard rules` section of `AGENTS.md`
- **THEN** no rubric criterion is satisfied by a rule stated there

#### Scenario: Rubric criteria are objective
- **WHEN** a rubric criterion is read
- **THEN** it names a concrete, checkable property of the answer (a type name, a method name, a value, a structure), not a quality judgement

### Requirement: Three arms
The plan SHALL define exactly three arms that receive the identical task prompt: `none` with no documentation access, `web` with WebFetch restricted to the two documentation sites starting from their `llms.txt`, and `snotra` with only the `list_pages`, `search_docs` and `read_page` tools.

#### Scenario: Identical task prompt
- **WHEN** the prompts of the three arms for one task are compared
- **THEN** they differ only in the paragraph that states which documentation access is allowed

#### Scenario: Arm violation
- **WHEN** a subject reports a tool call that its arm does not allow
- **THEN** the plan requires the result to be discarded and the task and arm to be run once more

### Requirement: Metrics
The plan SHALL define three metrics per task and arm: criteria met out of criteria total, total tokens of the subject, and number of tool calls of the subject.

#### Scenario: Metric not available
- **WHEN** the token count of a subject cannot be obtained
- **THEN** the cell is recorded as `n/a` and excluded from the arm's token mean, and the report states how many cells were excluded

### Requirement: Decision rule fixed in advance
The plan SHALL state, before any run, the rule that turns the per-arm summary into a verdict on whether snotra adds value over the `web` arm and over the `none` arm.

#### Scenario: Verdict over the web arm
- **WHEN** the `snotra` arm meets at least as many criteria as the `web` arm and uses fewer mean tokens, or meets more criteria
- **THEN** the verdict over the `web` arm is "adds value"

#### Scenario: No value over the web arm
- **WHEN** the `snotra` arm meets fewer criteria than the `web` arm, or the same number with equal or more mean tokens
- **THEN** the verdict over the `web` arm is "no measured value"

### Requirement: Report format
The plan SHALL define the report written to `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md`: run parameters (subject model, runs per cell), a per-task table with one row per task and the three metrics per arm, a per-arm summary, the verdict and the list of discarded or excluded cells.

#### Scenario: Report states its sample size
- **WHEN** a report is written
- **THEN** it states the subject model, the number of tasks and the runs per cell next to the verdict

