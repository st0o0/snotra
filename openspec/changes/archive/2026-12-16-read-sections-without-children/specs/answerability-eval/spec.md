## ADDED Requirements

### Requirement: Answer tasks of the docfx set
The test project SHALL define 6 answer tasks, one for each task D01 to D06 of the `docfx` task set of the benchmark plan, with the prompt verbatim from the plan and facts taken from a frozen copy of the `akka` pages the plan cites. These tasks SHALL be evaluated against a fixture that holds only the `akka` pages, apart from the fixture of the tasks T01 to T12, so that the ranking of one set does not depend on the pages of the other.

#### Scenario: One task per benchmark task
- **WHEN** the docfx answer tasks are inspected
- **THEN** their ids are D01 to D06 in order and each has at least one fact

#### Scenario: Every fact is on its page
- **WHEN** the docfx answer tasks are validated against the akka fixture
- **THEN** every fact literal occurs on its named fixture page, compared with whitespace normalised and case sensitive

#### Scenario: The llms evaluation is unchanged by the akka pages
- **WHEN** the tasks T01 to T12 are evaluated
- **THEN** no page of the akka fixture is searched

### Requirement: Docfx answerability snapshot
A snapshot test SHALL record the report of the tasks D01 to D06 in the format of the report of T01 to T12, and a test SHALL fail when the total retrieved characters of the docfx tasks are not below their whole-page baseline.

#### Scenario: A read returns more text
- **WHEN** a change makes `read_page` return a section with large sub-sections again
- **THEN** the snapshot test fails and the diff shows the retrieved characters of the task
