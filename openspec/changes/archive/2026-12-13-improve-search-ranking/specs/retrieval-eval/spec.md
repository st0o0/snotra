## MODIFIED Requirements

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

## ADDED Requirements

### Requirement: Quality floors
A test SHALL fail when the retrieval metrics over the golden queries that are not hold-out fall below these floors: keyword hit@1 0.600 and hit@5 1.000, natural language hit@5 0.700, cross-source hit@5 0.625, paraphrase hit@5 0.300, overall hit@5 0.700.

#### Scenario: Floors hold
- **WHEN** the evaluation runs on the approved ranking
- **THEN** every floor is met

#### Scenario: A floor is broken
- **WHEN** a change to search lowers natural language hit@5 below 0.700
- **THEN** the floor test fails and names the category, the metric, the floor and the measured value
