## ADDED Requirements

### Requirement: A source entry can carry a description
A source entry in `.snotra.json` MAY carry an optional string `description`, one line that says what the source covers. The system SHALL trim it and treat a blank value as none. Sources given as URLs on the command line SHALL have no description.

#### Scenario: Entry with a description
- **WHEN** an entry has the description `  Binding .NET conventions  `
- **THEN** the source is loaded with the description `Binding .NET conventions`

#### Scenario: Blank description
- **WHEN** an entry has the description `   `
- **THEN** the source is loaded without a description

#### Scenario: Argument source
- **WHEN** a source comes from a command line URL
- **THEN** it has no description
