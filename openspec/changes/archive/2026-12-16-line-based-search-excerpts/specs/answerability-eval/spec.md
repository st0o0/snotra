## ADDED Requirements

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
