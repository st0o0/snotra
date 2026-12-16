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
The plan SHALL group its tasks into named task sets. The set `llms` SHALL define 12 tasks on the sources `anvil` and `terp`. Each task of every set SHALL have an id, a prompt that asks for a short code or design answer, the documentation page that holds the answer, and a rubric of 2 to 4 criteria that can each be judged met or not met from the answer text alone.

#### Scenario: Tasks cover both sources
- **WHEN** the task set `llms` is inspected
- **THEN** at least 4 tasks depend on `anvil` pages, at least 4 on `terp` pages and at least 2 on both

#### Scenario: Tasks are not answerable from the repository instructions
- **WHEN** a task is checked against the `Hard rules` section of `AGENTS.md`
- **THEN** no rubric criterion is satisfied by a rule stated there

#### Scenario: Rubric criteria are objective
- **WHEN** a rubric criterion is read
- **THEN** it names a concrete, checkable property of the answer (a type name, a method name, a value, a structure), not a quality judgement

### Requirement: Three arms
The plan SHALL define exactly three arms that receive the identical task prompt: `none` with no documentation access, `web` with WebFetch restricted to the documentation sites of the task set, and `snotra` with only the `list_pages`, `search_docs` and `read_page` tools. For the set `llms` the `web` arm starts from the `llms.txt` of the two sites; for the set `docfx` it starts from the home page of the site.

#### Scenario: Identical task prompt
- **WHEN** the prompts of the three arms for one task are compared
- **THEN** they differ only in the paragraph that states which documentation access is allowed

#### Scenario: Arm violation
- **WHEN** a subject reports a tool call that its arm does not allow
- **THEN** the plan requires the result to be discarded and the task and arm to be run once more

#### Scenario: Web arm of the docfx set
- **WHEN** the `web` arm paragraph of the set `docfx` is read
- **THEN** it allows WebFetch only for URLs that start with `https://getakka.net` and names `https://getakka.net/` as the starting point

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

### Requirement: Task set for a site without llms.txt
The plan SHALL define a task set `docfx` of 6 tasks whose answers stand on pages of the source `akka` (https://getakka.net), a DocFX site that publishes no `llms.txt`.

#### Scenario: Source of the docfx set
- **WHEN** the task set `docfx` is inspected
- **THEN** every task names at least one page of the source `akka` and no page of `anvil` or `terp`

#### Scenario: Criteria rest on documented specifics
- **WHEN** a rubric criterion of the set `docfx` is read
- **THEN** it names a value, a name or a rule that is stated on the cited page, and at least 2 criteria of each task are a default value, a setting name or a documented limit

### Requirement: Results per task set
The plan SHALL require the per-arm summary and the verdict to be computed separately for each task set that was run, and SHALL forbid adding criteria or tokens of different task sets together.

#### Scenario: Two sets in one report
- **WHEN** a run covers the sets `llms` and `docfx`
- **THEN** the report has one per-arm summary and one verdict table per set

### Requirement: Repeated runs per cell
The plan SHALL allow each cell (one task in one arm) to be run more than once with the identical prompt, each run by a fresh subject. Criteria met SHALL be summed over all graded runs of an arm, and tokens and tool calls SHALL be averaged over all runs of an arm. The decision rule SHALL be applied to these sums and means without any other change.

#### Scenario: Three runs per cell
- **WHEN** the set `docfx` (6 tasks, 24 criteria) is run with 3 runs per cell and no run is excluded
- **THEN** each arm is reported with a denominator of 72 criteria and its mean tokens over 18 runs

#### Scenario: One run excluded
- **WHEN** one run of one cell is excluded for an arm violation
- **THEN** that run is left out of the sums and means of its arm, the other runs of the cell stay, and the arms are compared by share

### Requirement: Stability table
The report SHALL contain, for every task set that was run with more than one run per cell, a table that states per task and arm in how many of the graded runs every criterion was met. The table SHALL NOT enter the verdict.

#### Scenario: Difference from one task
- **WHEN** the `web` arm meets every criterion of D06 in 1 of 3 runs and the `snotra` arm in 3 of 3 runs
- **THEN** the stability table shows `1/3` and `3/3` for D06 in the two arms

### Requirement: Arm paragraph is the only tool rule for a subject
The subject prompt of the plan SHALL state, in the part that is the same for every arm, that the arm paragraph is the only rule about tools for the task, that instructions elsewhere in the subject's context that ask for a tool call do not apply, and that a call outside the arm makes the run invalid even when it is refused. It SHALL state that the tool-call list contains the `ToolSearch` call and does not contain the hand-back of the reply.

#### Scenario: Prompts still differ only in the arm paragraph
- **WHEN** the prompts of the three arms for one task are compared
- **THEN** the added sentence is word for word the same in all three

#### Scenario: Instruction of another server
- **WHEN** a subject's context holds an instruction of an MCP server to call one of its tools first
- **THEN** the subject prompt tells the subject that this instruction does not apply to the task

### Requirement: Grading rules
The plan SHALL contain a `Grading` section that states that equivalent spellings of the same value count as the same value (the HOCON booleans `on`, `true`, `yes` and `off`, `false`, `no`; a duration or a size with the same amount in another notation) and that a criterion is applied the same way to every answer.

#### Scenario: Boolean spelled differently
- **WHEN** a criterion requires `enabled = false` and an answer sets `enabled = off`
- **THEN** the criterion is met with respect to that value

### Requirement: Grader notes in the report
The report format SHALL contain a `Grader notes` section that lists every criterion that was not graded and every case in which the grader graded the same value differently for different answers, with the largest possible effect on the criteria sum of each arm.

#### Scenario: Uneven grading
- **WHEN** a grader grades the same value as met for one answer and as not met for another
- **THEN** the grades are kept, and the report names the task, the criterion, the runs and by how many criteria the sum of an arm could differ

#### Scenario: Nothing to note
- **WHEN** no criterion was left ungraded and no uneven grading was found
- **THEN** the section says `none`

### Requirement: The plan explains the token metric
The plan SHALL state what the token total of a subject is (the context of its last model call plus the output of that call), that the harness adds a fixed amount of context after the first tool call of a subject which the `none` arm never carries, and that `WebFetch` reads pages with a model whose usage is not part of the subject's tokens. It SHALL give the date and the setup the figures were measured in and SHALL state that the decision rule is unchanged.

#### Scenario: Reading Tokens minus none
- **WHEN** a reader looks up what `Tokens minus none` contains
- **THEN** the plan says that it holds the fixed step in both documentation arms and names the size measured

### Requirement: Cost detail in the report
The report format SHALL contain, per task set, a `Cost detail` table with the mean model calls, the mean output tokens and the mean tokens processed over all calls per run, for each arm. The table SHALL be marked as information that does not enter the verdict, and SHALL be replaced by a note when the transcripts of the subjects are not at hand.

#### Scenario: Many calls in one arm
- **WHEN** the `web` arm makes 5.7 model calls per run and the `snotra` arm 3.6
- **THEN** the table shows both numbers and the tokens processed of both arms

