## 1. Source description

- [x] 1.1 Read the Anvil pages for coding standards, type design, testing philosophy and assertions
- [x] 1.2 Test and implement `Description` on `SnotraProjectSource`, `SourceDefinition` and `SourceRegistry`
- [x] 1.3 Test and implement the description line in `list_pages`
- [x] 1.4 Test and implement `ServerInstructions.For` and wire it in `McpSetup`
- [x] 1.5 Add descriptions to the repo's `.snotra.json`

## 2. Grouped hits

- [x] 2.1 Test and implement `PageHits` and `PageGrouping.Group`
- [x] 2.2 Test and implement the grouped `search_docs` output with the `Read:` line, update the tool description and snapshots

## 3. Docs and validation

- [x] 3.1 Update README, e2e plan and e2e skill for the new output format and the `description` field
- [x] 3.2 `dotnet build`, tests, `dotnet format --verify-no-changes`, slopwatch
- [x] 3.3 Archive the change and run `openspec validate --all --strict`
