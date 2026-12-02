# source-kinds Specification

## Purpose
Define the source kinds (llms, docfx, negotiated, html), how a kind is chosen or probed, and what tools report a source cannot do.
## Requirements
### Requirement: Sources have a kind
Every source SHALL be served by exactly one kind out of `llms`, `docfx`, `negotiated` and `html`. The kind SHALL be taken from the `kind` field of the project file when present.

#### Scenario: Kind named in the project file
- **WHEN** a source entry has `"kind": "docfx"`
- **THEN** the source is handled as a DocFX site without probing

#### Scenario: Unknown kind
- **WHEN** a source entry names a kind the tool does not know
- **THEN** the entry is skipped, the others are loaded, and the problem is logged

#### Scenario: Existing project file
- **WHEN** a project file written before this change lists a site with `llms.txt` and no `kind`
- **THEN** the source works as before

### Requirement: The kind is probed when it is not named
On refresh of a source without a named kind the system SHALL probe for `llms.txt`, then `toc.json`, then markdown content negotiation, then `sitemap.xml`, use the first that succeeds and remember it for the source.

#### Scenario: Site with llms.txt
- **WHEN** the site answers 200 for `/llms.txt`
- **THEN** the kind is `llms` and no further probe is sent

#### Scenario: DocFX site
- **WHEN** `/llms.txt` is 404 and `/toc.json` returns a DocFX table of contents
- **THEN** the kind is `docfx`

#### Scenario: Site that negotiates markdown
- **WHEN** neither file exists and the base URL answers `text/markdown` to `Accept: text/markdown`
- **THEN** the kind is `negotiated`

#### Scenario: Plain website
- **WHEN** none of the above succeeds and `/sitemap.xml` exists
- **THEN** the kind is `html`

#### Scenario: Nothing usable
- **WHEN** every probe fails
- **THEN** the refresh result for the source is failed with a reason naming what was tried

#### Scenario: Probe result is reused
- **WHEN** a source was probed before and is refreshed again
- **THEN** no probe request is sent

### Requirement: Tools say what a source cannot do
`search_docs` SHALL state which loaded sources are not searchable, and `list_pages` SHALL state when a source has no index.

#### Scenario: Search across mixed sources
- **WHEN** `search_docs` runs with one searchable and one on-demand source loaded
- **THEN** results come from the searchable source and one line names the source that was not searched and why

#### Scenario: Listing a source without an index
- **WHEN** `list_pages` is called for an on-demand source without a configured index
- **THEN** the result says that pages are read by URL with `read_page`

