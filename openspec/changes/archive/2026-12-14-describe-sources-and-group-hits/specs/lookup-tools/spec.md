## ADDED Requirements

### Requirement: A source description is shown by list_pages
`list_pages` SHALL print the description of a source on its own line directly under the line `# <name> (<n> pages)`, when the source has one. The header line itself SHALL NOT change.

#### Scenario: Source with a description
- **WHEN** a source has the description `Terp foundation library` and `list_pages` lists it
- **THEN** the line after `# <name> (<n> pages)` is `Terp foundation library`

#### Scenario: Source without a description
- **WHEN** a source has no description
- **THEN** the page list follows the header line directly

### Requirement: The server instructions name the loaded sources
The MCP server instructions SHALL list the loaded sources after the usage text, one line per source (`- name` or `- name: description`): the name and, when there is one, the description. The text SHALL be computed from the loaded sources when the server options are built.

#### Scenario: Sources with and without a description
- **WHEN** one source has a description and another has none
- **THEN** the instructions contain `- name: description` for the first and `- name` for the second

#### Scenario: No sources
- **WHEN** no source is loaded
- **THEN** the instructions contain the usage text and no source list

### Requirement: Search hits are grouped by page
`search_docs` SHALL print one block per page. The pages SHALL be in the order of their best hit; the hit sections of a page SHALL be listed in rank order as `- <heading>: <excerpt>`. The first line SHALL be `Found <s> section(s) on <p> page(s) for '<query>':`. After the sections the block SHALL name the call that reads them: `Read: read_page(source: "<source>", path: "<path>", heading: "<h1>; <h2>")`, with the plain-text headings of all hit sections of the page joined by `; `. A hit on the page lead-in is left out of the heading list; when a page has only such hits the call has no `heading`. The limit SHALL still count sections.

#### Scenario: Two hits on one page
- **WHEN** two sections of one page and one section of another page match
- **THEN** the result has two blocks, the first with two bullets and a `Read:` line naming both headings joined by `; `

#### Scenario: Page order follows the best hit
- **WHEN** the best hit is on page B and the second best on page A, and the third on page B
- **THEN** page B is printed first with two bullets and page A second

#### Scenario: Limit counts sections
- **WHEN** `search_docs` is called with a limit of 3 and more sections match
- **THEN** the header says `Found 3 section(s)` and the blocks together list three bullets

#### Scenario: Lead-in hit only
- **WHEN** the only hit of a page is its lead-in
- **THEN** the `Read:` line of that page has no `heading`

#### Scenario: Read call is accepted by read_page
- **WHEN** the headings of a `Read:` line are passed to `read_page` for that page
- **THEN** every hit section is returned
