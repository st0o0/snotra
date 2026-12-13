# value-benchmark-skill Specification

## Purpose
TBD - created by archiving change add-value-benchmark. Update Purpose after archive.
## Requirements
### Requirement: Skill is invocable as /value-benchmark
The skill SHALL be defined at `.claude/skills/value-benchmark/skill.md` and SHALL execute the plan in `benchmark/BENCHMARK-PLAN.md`. It SHALL accept an optional subject model and an optional task set.

#### Scenario: Skill invocation
- **WHEN** the user types `/value-benchmark`
- **THEN** the run starts with the preflight checks of the plan

#### Scenario: Subject model argument
- **WHEN** the user types `/value-benchmark sonnet`
- **THEN** the subjects run on Sonnet; without an argument they run on Haiku

#### Scenario: Task set argument
- **WHEN** the user types `/value-benchmark haiku docfx`
- **THEN** only the tasks of the set `docfx` are run; without a set argument every set is run

### Requirement: Preflight aborts on failure
The skill SHALL verify, for every task set it is about to run, that the snotra tools are available with the sources of that set loaded and that the starting URLs of the set's `web` arm can be fetched, and SHALL abort without running any task when a check fails.

#### Scenario: Web arm not reachable
- **WHEN** the `llms.txt` of one site cannot be fetched
- **THEN** the run stops, no subject is started and the user is told which check failed

#### Scenario: Source of the docfx set not loaded
- **WHEN** the set `docfx` is to be run and `list_pages` shows no source `akka`
- **THEN** the run stops, no subject is started and the user is told to add the source, run `snotra refresh` and reconnect the server

### Requirement: One isolated subject per task and arm
The skill SHALL start one fresh subagent per task and arm, so that documentation read for one task is not available to another, and SHALL start the subjects of independent cells in parallel batches.

#### Scenario: Cell isolation
- **WHEN** 12 tasks are run in 3 arms with 1 run per cell
- **THEN** 36 subject subagents are started, each with exactly one task

#### Scenario: Subject output
- **WHEN** a subject finishes
- **THEN** it returns its answer and the list of tool calls it made, and nothing else

#### Scenario: Cell count of the docfx set
- **WHEN** the set `docfx` is run with 1 run per cell
- **THEN** 18 subject subagents are started, each with exactly one task

### Requirement: Blind grading
The skill SHALL have answers graded against the task rubric by a grader subagent that receives the answers under opaque ids without the arm, and SHALL map the grades back to arms only after grading.

#### Scenario: Grader input
- **WHEN** the grader receives the answers of one task
- **THEN** the input contains the rubric and the answers in shuffled order with opaque ids, and no arm name or tool-call list

#### Scenario: Grader output
- **WHEN** the grader finishes
- **THEN** it returns, per answer id and criterion, met or not met with a one-line reason

### Requirement: Metrics come from the harness, not from the subject
The skill SHALL take the token count and tool-call count of each subject from the usage data the Agent tool reports, and SHALL use the subject's own tool-call list only to check the arm restriction.

#### Scenario: Arm violation detected
- **WHEN** a subject's tool-call list contains a tool its arm does not allow
- **THEN** the result is discarded, the cell is run once more and the report lists the discarded run

### Requirement: Plan is never edited during a run
The skill SHALL NOT modify `benchmark/BENCHMARK-PLAN.md` during execution, and SHALL NOT drop or reword a task because of its result.

#### Scenario: Plan integrity
- **WHEN** a run completes
- **THEN** `benchmark/BENCHMARK-PLAN.md` is unchanged and every task of the plan appears in the report

### Requirement: Report generation
The skill SHALL write `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md` in the format of the plan and SHALL derive the verdict only from the plan's decision rule.

#### Scenario: Report written
- **WHEN** grading is complete
- **THEN** the report file exists with the per-task table, the per-arm summary, the verdict and the run parameters

### Requirement: Runs argument
The skill SHALL accept the number of runs per cell as an optional third argument, an integer from 1 to 5 with the default 1, and SHALL start that many fresh subjects per task and arm. It SHALL reject any other value before a subject is started.

#### Scenario: Three runs of the docfx set
- **WHEN** the user types `/value-benchmark haiku docfx 3`
- **THEN** 54 subject subagents are started, three per task and arm, each with exactly one task

#### Scenario: Default
- **WHEN** the user types `/value-benchmark haiku docfx`
- **THEN** 18 subject subagents are started

#### Scenario: Value out of range
- **WHEN** the user types `/value-benchmark haiku docfx 9`
- **THEN** the run stops before any subject is started and the user is told that 1 to 5 runs are accepted

### Requirement: One grader per task over all runs
The skill SHALL give the grader of a task the answers of all graded runs of all arms of that task in one list, under opaque ids in random order, and SHALL map the ids back to arm and run only after grading.

#### Scenario: Grader input with three runs
- **WHEN** a task was run 3 times in each of the 3 arms and no run was excluded
- **THEN** its grader receives 9 answers under 9 opaque ids and returns one line per answer and criterion

