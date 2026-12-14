## Why

No test talks to the server through the MCP protocol; every test calls a tool class directly. Probing the native binary by hand showed four defects that only the protocol exposes: a call without a required argument answers `An error occurred invoking 'search_docs'.`, the tools carry no annotations, tool output has `\r\n` on Windows and `\n` elsewhere, and `serverInfo.version` is the assembly version (`0.1.0.0`) instead of the package version.

## What Changes

- The transport-independent part of the server (options, tools, request filter) moves out of `McpSetup` into `AddSnotraMcpServer`; `McpSetup` adds the stdio transport on top.
- A call-tool filter answers a call with missing required arguments with `isError: true` and a text naming the tool and every missing argument.
- All three tools carry annotations: read-only, idempotent, not destructive; `read_page` is open-world, `list_pages` and `search_docs` are not.
- Every tool output goes through `OutputLimit.Truncate`, which now turns all line endings into `\n`.
- `serverInfo` is `Snotra` with the package version (`VersionInfo.Version`, no `+<commit>` suffix).
- Protocol tests run the real composition over in-memory pipes with a real `McpClient`: `initialize`, a Verify snapshot of `tools/list`, one `tools/call` per tool, the error cases, no `\r` in any output.
- `scripts/smoke-mcp.ps1` drives a published native executable over stdio; the `pack` job of the release workflow runs it for `win-x64`, `linux-x64` and `osx-arm64`.

## Capabilities

### New Capabilities
- `mcp-protocol`: the server as an MCP client sees it (identity, tool list contract, error answers) and the smoke test of the native binary

### Modified Capabilities
- `lookup-tools`: required arguments, tool annotations, line endings

## Impact

`McpSetup`, new `SnotraMcpServer` and `RequiredArguments`, the three tool classes, `OutputLimit`, new tests with a Verify snapshot, `scripts/smoke-mcp.ps1`, `.github/workflows/release.yml`, README.
