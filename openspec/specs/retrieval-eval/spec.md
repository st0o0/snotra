# retrieval-eval Specification

## Purpose
TBD - created by archiving change add-retrieval-eval. Update Purpose after archive.
## Requirements
### Requirement: Frozen documentation fixture
The test project SHALL contain a frozen copy of the `anvil` and `terp` documentation sources (page index and page markdown) that the evaluation reads instead of the local cache or the network.

#### Scenario: Evaluation runs offline
- **WHEN** the evaluation runs on a machine with an empty `~/.snotra` cache and no network access
- **THEN** it completes and produces the same metrics as on any other machine

#### Scenario: Fixture covers both sources
- **WHEN** the fixture is loaded
- **THEN** it provides two searchable sources named `anvil` and `terp`, each with every page listed in its page index

### Requirement: Golden query set
The test project SHALL define a golden set of at least 30 queries. Each query SHALL have a category from a closed set (keyword, natural language, paraphrase, cross-source) and one or more acceptable targets, where a target is a source, a page path and an optional heading. The set is extend-only: a query is never removed, reworded or retargeted because of its rank. Queries added as hold-out SHALL be marked as such and reported separately.

#### Scenario: Every category is represented
- **WHEN** the golden set is inspected
- **THEN** each of the four categories has at least 5 queries

#### Scenario: Every target exists in the fixture
- **WHEN** the golden set is validated against the fixture
- **THEN** every target's source and page path exist, and every target heading exists on that page

#### Scenario: Known miss is included
- **WHEN** the golden set is inspected
- **THEN** it contains the query `how to register an actor with backoff supervision` with the terp pages `/akka/backoff.md` and `/akka/actor-registration.md` as acceptable targets

#### Scenario: Hold-out queries
- **WHEN** the golden set is inspected
- **THEN** it contains at least 10 queries marked as hold-out, with at least 2 in each category

### Requirement: Evaluation uses the tool's search path
The evaluation SHALL turn each query into terms and rank sections with the same code the `search_docs` tool uses, so that a change to ranking changes the evaluation result.

#### Scenario: Rank of a query
- **WHEN** a golden query is evaluated
- **THEN** its rank is the 1-based position of the first result that matches an acceptable target within the top 10 results, or no rank when none matches

#### Scenario: Target without heading
- **WHEN** an acceptable target has no heading
- **THEN** any section of that page counts as a match

#### Scenario: Target with heading
- **WHEN** an acceptable target has a heading
- **THEN** only the section with that heading on that page counts as a match

### Requirement: Ranking metrics
The evaluation SHALL compute hit@1, hit@5 and mean reciprocal rank over the golden set, overall and per category. A query without a rank contributes 0 to every metric.

#### Scenario: Hit at 1
- **WHEN** 3 of 4 queries have rank 1 and one has no rank
- **THEN** hit@1 is 0.75

#### Scenario: Hit at 5
- **WHEN** the ranks of 4 queries are 1, 3, 6 and none
- **THEN** hit@5 is 0.5

#### Scenario: Mean reciprocal rank
- **WHEN** the ranks of 4 queries are 1, 2, 4 and none
- **THEN** the mean reciprocal rank is 0.4375

### Requirement: Baseline snapshot
A snapshot test SHALL record the overall metrics, the metrics per category, the metrics of the hold-out queries and the rank of every golden query, and SHALL fail when any of them differs from the approved baseline.

#### Scenario: Ranking is unchanged
- **WHEN** the tests run without a change to search or the fixture
- **THEN** the snapshot test passes

#### Scenario: Ranking changes
- **WHEN** a change to search moves the rank of any golden query
- **THEN** the snapshot test fails and the diff shows the affected queries and metrics

#### Scenario: Baseline records the known miss
- **WHEN** the query `how to register an actor with backoff supervision` is evaluated
- **THEN** it is no longer a miss: its rank is 5 or better

### Requirement: Quality floors
A test SHALL fail when the retrieval metrics over the golden queries that are not hold-out fall below these floors: keyword hit@1 0.700 and hit@5 1.000, natural language hit@5 0.900, cross-source hit@5 0.875, paraphrase hit@5 0.900, overall hit@5 0.900.

#### Scenario: Floors hold
- **WHEN** the evaluation runs on the approved ranking
- **THEN** every floor is met

#### Scenario: A floor is broken
- **WHEN** a change to search lowers natural language hit@5 below 0.900
- **THEN** the floor test fails and names the category, the metric, the floor and the measured value

