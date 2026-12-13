## Why

The value benchmark of 2026-12-13 (set `docfx`) shows snotra level with or ahead of `web` on correctness, but not cheaper: 68376 mean tokens against 66048 and 4.50 tool calls against 4.67. The `snotra` subjects lost calls between `search_docs` and `read_page`:

- D01 passed the heading `Automatic ActorSystem and Process Termination` twice and got "No section", because the page writes it as ``Automatic `ActorSystem` and Process Termination`` and `read_page` compares the text literally. The subject then read the whole page.
- D03, D04 and D05 each read three sections of one page with three `read_page` calls.

Every call resends the conversation, so a saved call is the largest saving available.

## What Changes

- `read_page` matches a heading by its plain text: inline markdown marks (backticks, emphasis, link syntax), case and runs of whitespace are ignored.
- When no heading has that plain text, `read_page` returns the one section whose heading contains the requested text, if exactly one does.
- `read_page` accepts several headings in one call, separated by `;`, and returns the sections in page order, each once.
- When some of the requested headings are missing, the found sections are returned and the missing ones are named with the list of headings of the page.
- The tool descriptions of `search_docs` and `read_page` say that several sections of one page are read in one call.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `lookup-tools`: reading a page gains tolerant heading matching and reading several sections in one call.

## Impact

- `src/Snotra/Parsing/MarkdownSections.cs`, `src/Snotra/Lookup/DocumentationLibrary.cs`, `src/Snotra/Tools/ReadPageTools.cs`, `src/Snotra/Tools/SearchDocsTools.cs` (description only).
- Tests in `src/Snotra.Tests/Parsing` and `src/Snotra.Tests/Tools`.
- README tool table if it describes the `heading` argument.
- No change to the cache, the source kinds or the ranking.
