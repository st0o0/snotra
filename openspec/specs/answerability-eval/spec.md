# answerability-eval Specification

## Purpose
TBD - created by archiving change add-answerability-eval. Update Purpose after archive.
## Requirements
### Requirement: Answer tasks with literal facts
The test project SHALL define 12 answer tasks, one for each task T01 to T12 of the `llms` task set of the benchmark plan. A task SHALL have an id, the prompt verbatim from the plan and one or more facts. A fact SHALL be a literal string with the source and page path of the fixture page it is taken from.

#### Scenario: One task per benchmark task
- **WHEN** the answer tasks are inspected
- **THEN** their ids are T01 to T12 in order and each has at least one fact

#### Scenario: Every fact is on its page
- **WHEN** the answer tasks are validated against the fixture
- **THEN** every fact literal occurs on its named fixture page, compared with whitespace normalised and case sensitive

### Requirement: Scripted agent uses the tools
The evaluation SHALL run each task through a scripted agent that calls `search_docs` once over all sources with the task prompt as query and the default limit of 6 sections, and then reads, with `read_page` and the arguments of the `Read:` lines of the search output, the hit sections of the first 2 pages. The pages read and the limit SHALL be named constants in one place. The agent SHALL use the tool classes, so that a change to the tools changes the result.

#### Scenario: At most three calls
- **WHEN** a task is run and the search finds hits on 2 or more pages
- **THEN** the agent made exactly 3 calls: one search and two reads

#### Scenario: Fewer pages than the limit
- **WHEN** the search finds hits on a single page
- **THEN** the agent made 2 calls: one search and one read

#### Scenario: Reads follow the Read line
- **WHEN** the search output names a page with headings in its `Read:` line
- **THEN** the agent reads that page with exactly those headings

### Requirement: Answerability measures
For each task the evaluation SHALL compute the facts found in the retrieved text (the search output plus the read outputs, whitespace normalised, ordinal comparison) out of the facts total, whether the task is answerable (all facts found), the characters of the retrieved text and the characters of the whole-page baseline. The baseline SHALL be the `llms.txt` of every source the facts of the task come from plus the full text of every page the facts of the task come from. Characters SHALL be counted with line endings normalised to `\n`.

#### Scenario: Fact found despite line breaks
- **WHEN** a fact literal is spread over two lines in the retrieved text
- **THEN** it counts as found

#### Scenario: Baseline of a two-source task
- **WHEN** the facts of a task come from one anvil page and one terp page
- **THEN** its baseline is the characters of both `llms.txt` files plus both pages

### Requirement: Answerability baseline snapshot
A snapshot test SHALL record one line per task (id, facts found and total, missing facts named, calls, retrieved characters, baseline characters, ratio) and the totals (answerable tasks, share of facts found, total retrieved characters, total baseline characters, ratio), formatted with the invariant culture in task order, and SHALL fail when any of them differs from the approved snapshot.

#### Scenario: Result unchanged
- **WHEN** the tests run without a change to search, the tools or the fixture
- **THEN** the snapshot test passes

#### Scenario: A fact is lost
- **WHEN** a change to ranking pushes a needed section out of the text the agent reads
- **THEN** the snapshot test fails and the diff names the task and the missing fact

### Requirement: Answerability floors
Tests SHALL fail when the share of facts found, the number of answerable tasks or the cost claim falls below its floor, the floors being set from the measured values of the approved code. The cost claim is that the total retrieved characters are below the total whole-page baseline.

#### Scenario: Floors hold
- **WHEN** the evaluation runs on the approved code
- **THEN** every floor is met

#### Scenario: A floor is broken
- **WHEN** a change lowers the share of facts found below its floor
- **THEN** the floor test fails and names the measure, the floor and the measured value

### Requirement: Evaluation scope is documented
The documentation SHALL state that the evaluation measures whether the facts reach the agent and at what cost, not whether a model answers correctly, and SHALL describe how to approve a changed snapshot.

#### Scenario: Scope stated
- **WHEN** the section on the answerability evaluation is read
- **THEN** it names the LLM benchmark as the measure of answer quality and gives the approval steps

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

### Requirement: Search-only measure with agent queries
The test project SHALL hold, for each task T01 to T12 and D01 to D06, the search queries a model wrote for it: every distinct query of the first run of the task in the `snotra` arm of the value benchmark with Haiku, verbatim. An evaluation SHALL run these queries through `search_docs` with the default limit and no read, and SHALL count per task the facts that occur in the outputs (whitespace normalised, ordinal comparison), the number of searches and the characters of the outputs. A snapshot test per task set SHALL record these figures per task and in total. A query SHALL NOT be edited because of its result.

#### Scenario: Every task has queries
- **WHEN** the agent queries are inspected
- **THEN** each of the 18 tasks has at least one query and no other id occurs

#### Scenario: An excerpt change loses facts
- **WHEN** a change to the excerpt makes fewer facts visible in the search outputs
- **THEN** a snapshot test fails and the diff names the tasks

### Requirement: Facts found in the search output alone
The report of the scripted agent SHALL state, per task and in total, how many facts occur in the output of its one search, apart from the facts found in the search and the reads together.

#### Scenario: Report line
- **WHEN** the report of a task is read
- **THEN** it shows the facts found, the facts in the search output alone, the missing facts, the calls and the characters

