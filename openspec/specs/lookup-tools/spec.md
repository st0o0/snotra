# lookup-tools Specification

## Purpose
MCP tools to list, search and read documentation pages across sources.
## Requirements
### Requirement: Pages can be listed
The system SHALL provide an MCP tool `list_pages` that returns, per source, the pages from `llms.txt` with title, path and description, optionally limited to one source.

#### Scenario: All sources
- **WHEN** `list_pages` is called without arguments and two sources are loaded
- **THEN** the result groups pages by source name and shows title, path and description for each

#### Scenario: One source
- **WHEN** `list_pages` is called with a source name
- **THEN** only that source's pages are returned

#### Scenario: Unknown source
- **WHEN** `list_pages` is called with a name that is not loaded
- **THEN** the result names the loaded sources and returns no pages

### Requirement: Documentation can be searched
The system SHALL provide an MCP tool `search_docs` that scores heading-delimited sections against the query and returns the best matches with source, page, heading and a short excerpt.

#### Scenario: Match in a heading outranks a match in body text
- **WHEN** one section has the query term in its heading and another only in its body
- **THEN** the heading match is ranked first

#### Scenario: Result limit
- **WHEN** `search_docs` is called with a limit of 3 and 10 sections match
- **THEN** exactly 3 results are returned

#### Scenario: No match
- **WHEN** no section contains any query term
- **THEN** the result says so and suggests `list_pages`

### Requirement: A page can be read
The system SHALL provide an MCP tool `read_page` that returns the text of one page, or of one section of it when a heading is given, truncated at the output limit with a notice.

#### Scenario: Whole page
- **WHEN** `read_page` is called with a source and a page path
- **THEN** the page markdown is returned

#### Scenario: One section
- **WHEN** `read_page` is called with a heading that exists on the page
- **THEN** only that section is returned

#### Scenario: Page not found
- **WHEN** the path does not exist in the source
- **THEN** the result lists the closest page paths

#### Scenario: Oversized page
- **WHEN** the page is longer than the output limit
- **THEN** the text is cut at a line break and ends with a truncation notice

### Requirement: Tools are registered explicitly
The system SHALL register its MCP tools by type, without assembly scanning, so the server stays compatible with Native AOT.

#### Scenario: Three tools registered
- **WHEN** the server starts
- **THEN** exactly `list_pages`, `search_docs` and `read_page` are registered, each by an explicit `WithTools<T>()` call

