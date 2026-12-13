## 1. Heading matching

- [x] 1.1 Write failing tests in `MarkdownSectionsTests` for plain-text matching (code marks, emphasis, link, whitespace, case), unique containment, ambiguous containment and exact-before-containment
- [x] 1.2 Implement the plain-text reduction and the two-step match in `MarkdownSections`

## 2. Several sections

- [x] 2.1 Write failing tests for several headings: page order, no repeated subsection, partial result, heading with a semicolon
- [x] 2.2 Implement resolving several headings in `MarkdownSections` and expose it through `DocumentationLibrary`
- [x] 2.3 Write failing tests in `ReadPageToolsTests` for the tool answers (two sections, partial result with the not-found line, none found)
- [x] 2.4 Implement the answers in `ReadPageTools`

## 3. Descriptions

- [x] 3.1 Update the `read_page` and `search_docs` tool descriptions and the `heading` parameter description (several headings separated by `;`, marks need not be typed)
- [x] 3.2 Update the README where it describes `read_page`

## 4. Verify

- [x] 4.1 `dotnet build src/snotra.slnx` with 0 warnings, all tests green
- [x] 4.2 `dotnet format src/snotra.slnx --verify-no-changes` and `dotnet slopwatch analyze -d . --fail-on warning`
