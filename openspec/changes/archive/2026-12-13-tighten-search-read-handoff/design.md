## Context

`ReadPageTools.ReadPage` takes `source`, `path` and an optional `heading`. `MarkdownSections.Extract` finds the first section of level 1 or deeper whose heading equals the requested text, ignoring case only, and returns it with its subsections. `search_docs` prints a hit as `[source] path - heading`, with the heading exactly as the page writes it, including inline markdown.

Agents retype headings and drop the backticks. They also want several sections of one page.

Anvil pages that apply: `/csharp/coding-standards/`, `/csharp/type-design/`, `/testing/philosophy/`, `/testing/assertions/`.

## Goals / Non-Goals

**Goals:**

- A heading copied from a search result or retyped without markdown marks finds its section.
- Several sections of one page in one call.

**Non-Goals:**

- Changing the ranking or the excerpt (separate change).
- Fuzzy matching by edit distance.
- A new tool or a new parameter.

## Decisions

### Plain-text comparison of headings

A heading is reduced to plain text for comparison: backticks, `*`, `_` used as emphasis marks and `~` are dropped, a link `[text](url)` becomes `text`, whitespace runs become one space, and the comparison ignores case. Both the requested heading and the headings of the page are reduced the same way. The heading shown to the agent stays as the page writes it.

Alternative considered: stripping marks when the page is indexed, so that search prints plain headings. Rejected: the heading in the returned markdown would differ from the one in the search result, and the exact text must still be accepted.

### Unique containment as the second step

When no heading equals the requested plain text, the section is returned whose plain heading contains the requested plain text, but only when exactly one heading does. Two or more candidates give no match, and the answer lists the headings as today. This covers a shortened heading without guessing.

### Several headings in one `heading` argument

The `heading` argument may hold several headings separated by `;`. The whole argument is tried as one heading first, so a heading that contains a semicolon still works. A separate array parameter was rejected: it adds a second way to say the same thing and array parameters need extra JSON type information under Native AOT.

Sections are returned in page order, separated by a blank line. A section that is contained in another requested section is not repeated.

### Partial result

When some headings are found and others are not, the found sections are returned, followed by one line naming the headings that were not found and the headings of the page. When none is found, the answer is the existing "No section" message.

### Where the code lives

`MarkdownSections` gets the plain-text reduction and a method that resolves a list of requested headings to sections; `ReadPageTools` only splits the argument and formats the answer. No new type unless the result needs one (a small record for found text plus missing headings).

## Risks / Trade-offs

- [Containment returns a section the agent did not mean] → Only on a unique candidate, and the returned text starts with its heading line.
- [A `;` inside a real heading] → The whole argument is tried first.
- [Longer answers hit the output limit] → `OutputLimit.Truncate` applies to the combined text as before.

## Open Questions

None.
