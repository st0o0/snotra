## ADDED Requirements

### Requirement: A heading is matched by its plain text
`read_page` SHALL compare the requested heading with the headings of the page by their plain text: inline markdown marks (backticks, emphasis marks, link syntax), letter case and runs of whitespace SHALL be ignored. When no heading has the requested plain text and exactly one heading contains it, that section SHALL be returned.

#### Scenario: Heading written without its code marks
- **WHEN** a page has the heading ``Automatic `ActorSystem` and Process Termination`` and `read_page` is called with the heading `Automatic ActorSystem and Process Termination`
- **THEN** that section is returned

#### Scenario: Heading with a link
- **WHEN** a page has the heading `Using [Terp](https://terp.example) hosting` and `read_page` is called with the heading `using terp hosting`
- **THEN** that section is returned

#### Scenario: Shortened heading with one candidate
- **WHEN** a page has the headings `Setup` and `Running the shutdown sequence` and `read_page` is called with the heading `shutdown sequence`
- **THEN** the section `Running the shutdown sequence` is returned

#### Scenario: Shortened heading with several candidates
- **WHEN** a page has the headings `Shutdown hooks` and `Shutdown phases` and `read_page` is called with the heading `Shutdown`
- **THEN** no section is returned and the answer lists the headings of the page

#### Scenario: Exact heading wins over containment
- **WHEN** a page has the headings `Recovery` and `Recovery customization` and `read_page` is called with the heading `Recovery`
- **THEN** the section `Recovery` is returned

### Requirement: Several sections can be read in one call
`read_page` SHALL accept several headings in the `heading` argument, separated by `;`, and SHALL return the matching sections in page order, each once. The whole argument SHALL be tried as one heading first. When some of the headings are not found, the found sections SHALL be returned together with a line that names the headings not found and lists the headings of the page.

#### Scenario: Two sections
- **WHEN** a page has the sections `Recovery`, `Internal Stash` and `Failures` in this order and `read_page` is called with the heading `Failures; Recovery`
- **THEN** the text of `Recovery` is returned followed by the text of `Failures`, and `Internal Stash` is not returned

#### Scenario: Section inside another requested section
- **WHEN** `Recovery` has the subsection `Recovery status` and `read_page` is called with the heading `Recovery; Recovery status`
- **THEN** the section `Recovery` with its subsection is returned and the subsection is not repeated

#### Scenario: One of the headings is missing
- **WHEN** `read_page` is called with the heading `Recovery; Snapshots` on a page without a heading `Snapshots`
- **THEN** the section `Recovery` is returned, followed by a line that names `Snapshots` as not found and lists the headings of the page

#### Scenario: Heading that contains a semicolon
- **WHEN** a page has the heading `Stop; then restart` and `read_page` is called with the heading `Stop; then restart`
- **THEN** that section is returned
