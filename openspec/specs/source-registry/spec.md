# source-registry Specification

## Purpose
Which documentation sources a project uses, read from .snotra.json and command line arguments.
## Requirements
### Requirement: Sources come from a project file
The system SHALL read documentation sources from a `.snotra.json` file found by walking up from the working directory to the repository root. Each source SHALL have a name and a base URL.

#### Scenario: File in the repository root
- **WHEN** snotra runs in `repo/src/App` and `repo/.snotra.json` lists two sources
- **THEN** both sources are loaded with their names and URLs

#### Scenario: No file
- **WHEN** no `.snotra.json` exists between the working directory and the repository root
- **THEN** the source list is empty and no error is raised

#### Scenario: Invalid entry
- **WHEN** an entry has no URL or a URL that is not absolute http or https
- **THEN** that entry is skipped, the others are loaded, and the problem is logged

#### Scenario: Duplicate names
- **WHEN** two entries share a name
- **THEN** the first is kept and the second is skipped and logged

### Requirement: Server mode accepts sources as arguments
In server mode the system SHALL add URLs given as command line arguments to the sources from the project file for that run.

#### Scenario: Argument adds a source
- **WHEN** the server starts with one URL argument and the project file lists one other source
- **THEN** both sources are available to the tools

#### Scenario: Argument repeats a file source
- **WHEN** an argument URL equals a URL from the project file
- **THEN** the source is loaded once

### Requirement: A source entry can carry kind options
A source entry in `.snotra.json` MAY carry the optional fields `kind`, `markdown`, `index` and `pages`. `markdown` and `index` SHALL be absolute http or https URLs; `pages` SHALL be a list of page paths or URLs. Entries without these fields stay valid.

#### Scenario: Entry with kind options
- **WHEN** an entry has `kind`, `markdown` and `index` set to valid values
- **THEN** the source is loaded with those values for its kind to use

#### Scenario: Invalid option URL
- **WHEN** `markdown` or `index` is not an absolute http or https URL
- **THEN** that entry is skipped, the others are loaded, and the problem is logged

#### Scenario: Duplicate URL
- **WHEN** two entries use the same base URL
- **THEN** the first is kept and the second is skipped and logged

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

