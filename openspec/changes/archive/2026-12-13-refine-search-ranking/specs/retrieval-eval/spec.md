## MODIFIED Requirements

### Requirement: Quality floors
A test SHALL fail when the retrieval metrics over the golden queries that are not hold-out fall below these floors: keyword hit@1 0.700 and hit@5 1.000, natural language hit@5 0.900, cross-source hit@5 0.875, paraphrase hit@5 0.900, overall hit@5 0.900.

#### Scenario: Floors hold
- **WHEN** the evaluation runs on the approved ranking
- **THEN** every floor is met

#### Scenario: A floor is broken
- **WHEN** a change to search lowers natural language hit@5 below 0.900
- **THEN** the floor test fails and names the category, the metric, the floor and the measured value
