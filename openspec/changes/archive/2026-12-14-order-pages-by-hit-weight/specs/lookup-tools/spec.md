## ADDED Requirements

### Requirement: Search hits are grouped by page in order of weight
`search_docs` SHALL print one block per page. The pages SHALL be in the order of the summed score of their hit sections, highest first, pages with equal sums in the order of their best hit; the hit sections of a page SHALL be listed in rank order as `- <heading>: <excerpt>`. The first line SHALL be `Found <s> section(s) on <p> page(s) for '<query>':`. After the sections the block SHALL name the call that reads them: `Read: read_page(source: "<source>", path: "<path>", heading: "<h1>; <h2>")`, with the plain-text headings of all hit sections of the page joined by `; `. A hit on the page lead-in is left out of the heading list; when a page has only such hits the call has no `heading`. The limit SHALL still count sections.

#### Scenario: Two hits on one page
- **WHEN** two sections of one page and one section of another page match
- **THEN** the result has two blocks, the first with two bullets and a `Read:` line naming both headings joined by `; `

#### Scenario: Page order follows the summed score
- **WHEN** the best hit is on page A and the second and third best hits are on page B and together score more than the hit on page A
- **THEN** page B is printed first with two bullets and page A second

#### Scenario: Equal sums keep the order of the best hit
- **WHEN** two pages have one hit each with the same score
- **THEN** the page whose hit ranks first is printed first

#### Scenario: Limit counts sections
- **WHEN** `search_docs` is called with a limit of 3 and more sections match
- **THEN** the header says `Found 3 section(s)` and the blocks together list three bullets

#### Scenario: Lead-in hit only
- **WHEN** the only hit of a page is its lead-in
- **THEN** the `Read:` line of that page has no `heading`

#### Scenario: Read call is accepted by read_page
- **WHEN** the headings of a `Read:` line are passed to `read_page` for that page
- **THEN** every hit section is returned


### Requirement: Default search limit
`search_docs` SHALL return at most 6 sections when no limit is given.

#### Scenario: No limit given
- **WHEN** `search_docs` is called without a limit and 10 sections match
- **THEN** the header says `Found 6 section(s)`

## REMOVED Requirements

### Requirement: Search hits are grouped by page
**Reason**: Pages are ordered by the summed score of their hits, no longer by their best hit.
**Migration**: Replaced by "Search hits are grouped by page in order of weight"; every other rule of the requirement is kept there.
