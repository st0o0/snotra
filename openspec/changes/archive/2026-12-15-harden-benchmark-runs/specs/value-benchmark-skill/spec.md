## ADDED Requirements

### Requirement: Subjects are started task by task
The skill SHALL start all arms and all runs of a task in the same message and SHALL size a batch in whole tasks. It MAY start the grader of a task as soon as every run of that task is settled, while subjects of other tasks are still running.

#### Scenario: Three runs per cell
- **WHEN** a set is run with 3 runs per cell
- **THEN** each message starts the 9 subjects of one task or the 18 subjects of two tasks

#### Scenario: Grader starts early
- **WHEN** the nine runs of D01 are settled and the subjects of D03 are still running
- **THEN** the grader of D01 may be started

### Requirement: Grader prompt may be handed over as a file
The skill SHALL allow the grader prompt to be written to a file outside the repository that the grader reads with exactly one `Read` call. The file SHALL hold the same text as the inline grader prompt, and the grader SHALL make no other tool call.

#### Scenario: Prompt from a file
- **WHEN** a grader is started with the path of its prompt file
- **THEN** it reads that file once, makes no other tool call and replies with the grade lines only

### Requirement: Grader anomalies
The skill SHALL rerun the grader of a task once when a grade line contradicts its own reason, and SHALL record the criterion as `not graded` when the contradiction returns. When a grader graded the same value differently for different answers, the skill SHALL keep the grades and record the case in the report with the largest possible effect per arm. The orchestrator SHALL NOT change a grade.

#### Scenario: Self-contradicting line
- **WHEN** a line says `not met` and its reason concludes that the criterion is met, in the first grading and in the rerun
- **THEN** the criterion of that answer is `not graded` and is left out of the numerator and the denominator

#### Scenario: Same value, different grades
- **WHEN** `enabled = off` is graded met for three answers and not met for one
- **THEN** all four grades stand and the report lists the case under `Grader notes`

### Requirement: Helper scripts
The skill SHALL ship `scripts/grader-prompt.js` and `scripts/report.js` next to `skill.md`. `grader-prompt.js` SHALL build the blind grader prompt of one task from the plan and the verbatim answers, draw the order of the answers at random and store the mapping of ids to subjects in a state file. `report.js` SHALL compute, for one task set, the per-arm summary, the per-task table, the stability table, the two verdicts by the plan's decision rule and the appendix, and SHALL print every inconsistency it finds instead of filling a gap. The skill SHALL describe the manual procedure as the fallback when a script reports a problem.

#### Scenario: Report of a finished run
- **WHEN** `report.js` is run on the transcript, the plan and the state file of the `docfx` run of 2026-12-15
- **THEN** it prints `no problems` and the per-arm summary `none 49/72`, `web 57/68`, `snotra 72/72` with both verdicts `adds value`

#### Scenario: Missing grade line
- **WHEN** a graded run has fewer grade lines than the task has criteria
- **THEN** `report.js` prints the run and the two counts as a problem

#### Scenario: Subject not found
- **WHEN** `grader-prompt.js` is given the name of a subject whose reply it cannot find
- **THEN** it writes no prompt file, names the subject and exits with an error
