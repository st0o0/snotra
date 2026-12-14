## MODIFIED Requirements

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
