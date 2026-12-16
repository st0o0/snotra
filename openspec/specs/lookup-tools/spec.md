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
The system SHALL provide an MCP tool `search_docs` that ranks heading-delimited sections against the query and returns the best matches with source, page, heading and a short excerpt. The query MAY be keywords or a question. Ranking SHALL match whole words without regard to case, weight a query word by how rare it is among the searched sections, normalise for section length, count a match in the section heading more than a match in body text, count a whole word more than a part of an identifier, and count the title and description of the page for each of its sections, but less than the section's own words.

#### Scenario: Match in a heading outranks a match in body text
- **WHEN** one section has the query term in its heading and another only in its body
- **THEN** the heading match is ranked first

#### Scenario: Result limit
- **WHEN** `search_docs` is called with a limit of 3 and 10 sections match
- **THEN** exactly 3 results are returned

#### Scenario: No match
- **WHEN** no section contains any query term
- **THEN** the result says so and suggests `list_pages`

#### Scenario: A word does not match inside another word
- **WHEN** the query is `to` and a section contains `stop` and `store` but not the word `to`
- **THEN** that section is not a match

#### Scenario: Function words do not decide the ranking
- **WHEN** the query is `how do I write a startup gate`, one long section contains `how`, `do`, `I`, `write` and `a` many times but neither `startup` nor `gate`, and a short section contains `startup gate`
- **THEN** the short section is ranked first

#### Scenario: Query of function words only
- **WHEN** every word of the query is a function word
- **THEN** the words are searched as given instead of being ignored

#### Scenario: A rare word weighs more than a common one
- **WHEN** the query has two words, one that occurs in most sections and one that occurs in a single section
- **THEN** the section with the rare word is ranked above sections that contain only the common word

#### Scenario: A long section does not win by length
- **WHEN** a short section and a section ten times as long contain the query word equally often
- **THEN** the short section is ranked first

#### Scenario: Singular and plural match
- **WHEN** the query is `actors` and a section contains only `actor`
- **THEN** that section is a match

#### Scenario: Identifier parts match
- **WHEN** the query is `validate options` and a section contains the identifier `IValidateOptions`
- **THEN** that section is a match

#### Scenario: Whole identifier matches
- **WHEN** the query is `IValidateOptions` and one section contains `IValidateOptions` while another contains the separate words `validate` and `options`
- **THEN** the section with the identifier is ranked first

#### Scenario: Page title counts for its sections
- **WHEN** the query is `backoff defaults` and a page titled `Backoff helpers` has a section `Defaults` whose text does not contain `backoff`
- **THEN** that section is ranked above a `Defaults` section of a page whose title and text do not contain `backoff`

#### Scenario: A match in the section outranks a match in the page title only
- **WHEN** the query is `backoff`, one section contains `backoff` in its body, and another section does not contain it but belongs to a page titled `Backoff`
- **THEN** the section that contains the word is ranked first

#### Scenario: Equal scores keep document order
- **WHEN** two sections have the same score
- **THEN** they are returned in the order of their sources, pages and position on the page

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

### Requirement: Search matches forms of a word
`search_docs` SHALL treat a word and its forms ending in `-ing`, `-ed` and `-ion`, with or without a final `e`, as the same word, in the query and in the documentation alike.

#### Scenario: Verb in the query, gerund in the heading
- **WHEN** a section has the heading `Naming` and the query is `how should I name actors`
- **THEN** that section matches the query word `name`

#### Scenario: Verb and noun
- **WHEN** a section says `Validation runs at startup` and the query is `validate`
- **THEN** that section is returned

#### Scenario: Doubled consonant
- **WHEN** a section says `the actor is stopped` and the query is `stop`
- **THEN** that section is returned

#### Scenario: Short words stay whole
- **WHEN** the query is `red`
- **THEN** it is searched as `red` and does not match a section that only says `r`

### Requirement: A heading match counts apart from the section length
`search_docs` SHALL add a fixed share of a query word's rarity to the score of a section whose heading contains that word, independent of the length of the section and of how often its body repeats the word.

#### Scenario: Heading match against repetition in a short body
- **WHEN** one section has the query word in its heading and once in a longer body, and another short section repeats it in its body only
- **THEN** the section with the word in its heading is ranked first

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

### Requirement: Excerpt of a search hit is built from the lines that carry the query
The excerpt of a hit SHALL consist of lines of the section body that contain at least one query term. Each line SHALL be valued by the rarity of the distinct query terms in it; a line inside a code fence, a line that contains `=` and a table row SHALL count 1.5 times. Lines SHALL be taken in the order of their value, a line that would take the excerpt beyond 300 characters being left out, and SHALL be printed in page order joined with ` ... `. A line longer than 160 characters SHALL be cut to 160 characters around its rarest query term, with `...` where text was cut. Code fence marks SHALL NOT be printed. When no line contains a query term, the excerpt SHALL be the first line of the body, and the heading when the body is empty.

#### Scenario: Setting line below a sentence
- **WHEN** a section has the sentence `Wait until the cluster is stable.` and, in a code fence, the line `stable-after = 20s`, and the query is `stable after`
- **THEN** the excerpt is `Wait until the cluster is stable. ... stable-after = 20s`

#### Scenario: Budget
- **WHEN** three lines of 150 characters each contain query terms
- **THEN** the excerpt holds the two lines worth most, in page order

#### Scenario: Table row
- **WHEN** a long sentence and the table row ``| `delta` | 3 seconds |`` both contain the query term
- **THEN** the excerpt ends with the table row

#### Scenario: Match only in the heading
- **WHEN** no line of the body contains a query term
- **THEN** the excerpt is the first line of the body

### Requirement: The search description discourages repeated queries
The description of `search_docs` SHALL say that one search per question is usually enough, that a hit should be read before searching again, and that a query should not be repeated in other words.

#### Scenario: Tool list
- **WHEN** a client lists the tools
- **THEN** the description of `search_docs` contains that guidance

