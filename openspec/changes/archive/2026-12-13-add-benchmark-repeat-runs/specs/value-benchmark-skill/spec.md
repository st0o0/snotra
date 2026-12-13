## ADDED Requirements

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
