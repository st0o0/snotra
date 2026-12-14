## ADDED Requirements

### Requirement: A missing required argument is named
A tool call that lacks a required argument of the tool's input schema SHALL be answered with `isError: true` and the text `<tool> needs the argument '<name>'.`, or `<tool> needs the arguments '<a>', '<b>'.` for several, listing every missing argument in schema order. The tool SHALL not run. The check SHALL read the `required` array of the input schema, without reflection.

#### Scenario: One argument missing
- **WHEN** `search_docs` is called without `query`
- **THEN** the result is an error with the text `search_docs needs the argument 'query'.`

#### Scenario: Several arguments missing
- **WHEN** `read_page` is called with only `heading`
- **THEN** the result is an error with the text `read_page needs the arguments 'source', 'path'.`

#### Scenario: Nothing required
- **WHEN** `list_pages` is called without arguments
- **THEN** the tool runs and its result is not an error

### Requirement: Tools are annotated as read-only
Every tool SHALL carry the annotations `readOnlyHint: true`, `idempotentHint: true` and `destructiveHint: false`. `openWorldHint` SHALL be `true` for `read_page`, which can fetch a page from the documentation site, and `false` for `list_pages` and `search_docs`, which read only the local cache.

#### Scenario: Annotations in the tool list
- **WHEN** a client lists the tools
- **THEN** each tool has the annotations above

### Requirement: Tool output uses line feeds
Every text a tool returns, results and error texts alike, SHALL contain `\n` as its only line ending, on every operating system. Every return of a tool SHALL go through `OutputLimit.Truncate`, which converts the line endings.

#### Scenario: Page with carriage returns
- **WHEN** a cached page has `\r\n` line endings and is read
- **THEN** the returned text contains no `\r`

#### Scenario: Output built with AppendLine
- **WHEN** `list_pages` or `search_docs` returns text built line by line
- **THEN** the text contains no `\r`

#### Scenario: Error text
- **WHEN** a tool answers an unknown source, an unknown page or an unknown section
- **THEN** the text contains no `\r`
