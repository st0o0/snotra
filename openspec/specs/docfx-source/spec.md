# docfx-source Specification

## Purpose
Mirror a DocFX site from its toc.json, with pages from a markdown base URL or converted from HTML.
## Requirements
### Requirement: The index comes from toc.json
The `docfx` kind SHALL build its page list from the site's `toc.json`, following nested tables of contents referenced by `tocHref`, and SHALL keep the hierarchy names as sections.

#### Scenario: Nested table of contents
- **WHEN** the root `toc.json` points to `articles/toc.html` and `articles/toc.json` lists pages under "Introduction"
- **THEN** those pages are listed with the section "Introduction" and paths relative to the site

#### Scenario: External and empty entries
- **WHEN** an item has no `href` or an absolute `href` outside the site
- **THEN** it is not listed as a page

### Requirement: Pages come from the markdown base URL
With a `markdown` base URL configured the kind SHALL fetch each page from that base with the `.html` extension replaced by `.md`, cache it, and serve it without its front matter.

#### Scenario: Page from the repository
- **WHEN** the index lists `articles/streams/basics.html` and the base is a raw repository URL
- **THEN** `<base>/articles/streams/basics.md` is fetched and cached as the page

#### Scenario: Source file missing
- **WHEN** the markdown URL returns 404
- **THEN** the page is skipped, the refresh continues, and the miss is logged

#### Scenario: No markdown base
- **WHEN** no `markdown` base is configured
- **THEN** pages are fetched as HTML and converted the way the `html` kind does

### Requirement: A mirrored DocFX source is searchable
Pages of a `docfx` source SHALL be available to `search_docs` and `read_page` like pages of an `llms` source.

#### Scenario: Search hit in a DocFX page
- **WHEN** `search_docs` is called with a term that occurs in a heading of a mirrored page
- **THEN** the hit names the source, the page path and the heading

