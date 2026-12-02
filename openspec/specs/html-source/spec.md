# html-source Specification

## Purpose
Make any website usable as a source through a sitemap or page list and HTML to markdown conversion.
## Requirements
### Requirement: The index comes from a sitemap or a page list
The `html` kind SHALL take its pages from the `pages` list of the source entry when present and otherwise from `sitemap.xml`, limited to URLs inside the source's base URL and to a configured maximum.

#### Scenario: Sitemap
- **WHEN** the sitemap lists 40 URLs of which 30 are inside the base URL
- **THEN** 30 pages are listed

#### Scenario: Page list in the project file
- **WHEN** the source entry lists three page paths
- **THEN** exactly those three pages are mirrored and the sitemap is not requested

#### Scenario: Site larger than the cap
- **WHEN** the sitemap has more pages than the maximum
- **THEN** the maximum number is mirrored and the refresh result states how many were left out

### Requirement: Pages are converted from HTML to markdown
The kind SHALL extract the main content of a page and convert headings, paragraphs, lists, code blocks, tables and links to markdown, leaving out navigation, header, footer, sidebars, scripts and styles.

#### Scenario: Page with a main element
- **WHEN** a page has `<main>` with a heading, a paragraph and a code block, surrounded by `<nav>` and `<footer>`
- **THEN** the cached page contains the heading, the paragraph and a fenced code block and nothing from the navigation or footer

#### Scenario: Page without semantic containers
- **WHEN** a page has neither `<main>` nor `<article>`
- **THEN** the body is converted with scripts and styles removed

#### Scenario: Page title
- **WHEN** the content has no first-level heading
- **THEN** the document title becomes the first heading

### Requirement: A mirrored website is searchable
Pages of an `html` source SHALL be available to `search_docs` and `read_page` like pages of an `llms` source.

#### Scenario: Search hit in a converted page
- **WHEN** `search_docs` is called with a term from a heading of a converted page
- **THEN** the hit names the source, the page URL path and the heading

