## ADDED Requirements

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
