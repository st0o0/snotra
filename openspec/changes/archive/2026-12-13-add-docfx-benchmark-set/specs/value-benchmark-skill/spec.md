## MODIFIED Requirements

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
