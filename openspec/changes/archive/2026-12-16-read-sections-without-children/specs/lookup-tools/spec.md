## ADDED Requirements

### Requirement: A large section is read without its sub-sections
When `read_page` is called with a heading whose section, including all its sub-sections, is longer than 6000 characters, the tool SHALL return the text of that section up to its first sub-heading, followed by a list of its direct sub-sections. Each entry of the list SHALL give the heading as plain text and the size in characters of that sub-section including its own sub-sections. A section of at most 6000 characters including its sub-sections SHALL be returned with them. A sub-section that is returned in the same call SHALL NOT appear in the list, and the list SHALL be left out when it would be empty.

#### Scenario: Large parent
- **WHEN** `Picking a Strategy` has 4500 characters of own text and six sub-sections of 1500 characters each, and `read_page` is called with the heading `Picking a Strategy`
- **THEN** the own text is returned, followed by a list of the six sub-sections with their sizes, and no text of a sub-section

#### Scenario: Small parent
- **WHEN** `Recovery` and its two sub-sections are 3300 characters together and `read_page` is called with the heading `Recovery`
- **THEN** the section is returned with both sub-sections and without a list

#### Scenario: Sub-section named explicitly
- **WHEN** `read_page` is called with the heading `Keep Majority`, a sub-section of the large section `Picking a Strategy`
- **THEN** the text of `Keep Majority` is returned

#### Scenario: Title of a long page
- **WHEN** `read_page` is called with the level 1 heading of a page of 25000 characters
- **THEN** the text before the first level 2 heading is returned, followed by the list of the level 2 sections with their sizes

#### Scenario: Whole page
- **WHEN** `read_page` is called without a heading
- **THEN** the whole page is returned as before

## MODIFIED Requirements

### Requirement: Several sections can be read in one call
`read_page` SHALL accept several headings in the `heading` argument, separated by `;`, and SHALL return the matching sections in page order, each once. The whole argument SHALL be tried as one heading first. When some of the headings are not found, the found sections SHALL be returned together with a line that names the headings not found and lists the headings of the page. A requested section SHALL be skipped only when an earlier requested section was returned with its sub-sections and contains it.

#### Scenario: Two sections
- **WHEN** a page has the sections `Recovery`, `Internal Stash` and `Failures` in this order and `read_page` is called with the heading `Failures; Recovery`
- **THEN** the text of `Recovery` is returned followed by the text of `Failures`, and `Internal Stash` is not returned

#### Scenario: Section inside another requested section
- **WHEN** `Recovery` has the subsection `Recovery status`, both together are at most 6000 characters, and `read_page` is called with the heading `Recovery; Recovery status`
- **THEN** the section `Recovery` with its subsection is returned and the subsection is not repeated

#### Scenario: Sub-section of a large requested section
- **WHEN** `Picking a Strategy` is longer than 6000 characters with its sub-sections and `read_page` is called with the heading `Picking a Strategy; Keep Majority`
- **THEN** the own text of `Picking a Strategy` is returned with a list of its sub-sections that does not name `Keep Majority`, followed by the text of `Keep Majority`

#### Scenario: One of the headings is missing
- **WHEN** `read_page` is called with the heading `Recovery; Snapshots` on a page without a heading `Snapshots`
- **THEN** the section `Recovery` is returned, followed by a line that names `Snapshots` as not found and lists the headings of the page

#### Scenario: Heading that contains a semicolon
- **WHEN** a page has the heading `Stop; then restart` and `read_page` is called with the heading `Stop; then restart`
- **THEN** that section is returned
