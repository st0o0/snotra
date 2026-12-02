## ADDED Requirements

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
