## ADDED Requirements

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
