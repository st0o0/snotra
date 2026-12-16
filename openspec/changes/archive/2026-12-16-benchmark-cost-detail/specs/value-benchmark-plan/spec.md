## ADDED Requirements

### Requirement: The plan explains the token metric
The plan SHALL state what the token total of a subject is (the context of its last model call plus the output of that call), that the harness adds a fixed amount of context after the first tool call of a subject which the `none` arm never carries, and that `WebFetch` reads pages with a model whose usage is not part of the subject's tokens. It SHALL give the date and the setup the figures were measured in and SHALL state that the decision rule is unchanged.

#### Scenario: Reading Tokens minus none
- **WHEN** a reader looks up what `Tokens minus none` contains
- **THEN** the plan says that it holds the fixed step in both documentation arms and names the size measured

### Requirement: Cost detail in the report
The report format SHALL contain, per task set, a `Cost detail` table with the mean model calls, the mean output tokens and the mean tokens processed over all calls per run, for each arm. The table SHALL be marked as information that does not enter the verdict, and SHALL be replaced by a note when the transcripts of the subjects are not at hand.

#### Scenario: Many calls in one arm
- **WHEN** the `web` arm makes 5.7 model calls per run and the `snotra` arm 3.6
- **THEN** the table shows both numbers and the tokens processed of both arms
