## ADDED Requirements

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
