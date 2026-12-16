## ADDED Requirements

### Requirement: Cost detail from the subjects' transcripts
`scripts/report.js` SHALL accept the folder of the subjects' transcripts as an optional last argument and SHALL then add the `Cost detail` table to its output: per arm the mean, over the graded runs, of the model calls, of the output tokens and of the tokens processed (context plus output of every call). For a name used more than once it SHALL take the latest transcript. A graded run without a transcript or without usage SHALL be printed as a problem.

#### Scenario: Run of 2026-12-15
- **WHEN** `report.js` is run on the `docfx` run of 2026-12-15 with the transcript folder
- **THEN** it prints `no problems` and the cost detail `none 1.6 calls`, `web 5.7 calls`, `snotra 3.6 calls`

#### Scenario: Folder not given
- **WHEN** `report.js` is run without the folder
- **THEN** its output is the same as before this change
