## 1. Server composition

- [x] 1.1 Extract `AddSnotraMcpServer` (options, tools, filter) from `McpSetup`, test harness over in-memory pipes with a real `McpClient`
- [x] 1.2 Tests and filter for missing required arguments
- [x] 1.3 Tests and attributes for the tool annotations
- [x] 1.4 Tests and `OutputLimit` for line feeds only, early returns included
- [x] 1.5 Tests and `ServerInfo` with the package version

## 2. Protocol tests

- [x] 2.1 `initialize`, `tools/list` snapshot, one call per tool, unknown tool, string limit, unknown source, no `\r`

## 3. Smoke test

- [x] 3.1 `scripts/smoke-mcp.ps1`, run against a native publish, passing and failing
- [x] 3.2 Step in the `pack` job of the release workflow for the three native rids

## 4. Docs and validation

- [x] 4.1 Update README
- [x] 4.2 `dotnet build`, tests, `dotnet format --verify-no-changes`, slopwatch
- [x] 4.3 Archive the change and run `openspec validate --all --strict`
