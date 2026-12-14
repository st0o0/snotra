# mcp-protocol Specification

## Purpose
The MCP server as a client sees it: identity, tool list contract, error answers, and the smoke test of the native binary.
## Requirements
### Requirement: The server composition is independent of the transport
The tools, the server options and the request filters SHALL be registered by one extension method on the service collection that does not choose a transport. The stdio server SHALL add the stdio transport on top of it; a test SHALL be able to add a stream transport over in-memory pipes instead.

#### Scenario: Protocol test over pipes
- **WHEN** the test host adds the composition and a stream transport, and an `McpClient` connects
- **THEN** the client can list and call the three tools through the real protocol

### Requirement: The server names itself with the package version
`initialize` SHALL answer `serverInfo.name` `Snotra` and `serverInfo.version` equal to the package version without a `+<commit>` suffix (`VersionInfo.Version`), and the server instructions of `lookup-tools`.

#### Scenario: Version shape
- **WHEN** a client initialises
- **THEN** `serverInfo.version` equals `VersionInfo.Version` and has the form `major.minor.patch` with an optional prerelease suffix

#### Scenario: Instructions
- **WHEN** a client initialises against one source with a description
- **THEN** the instructions start with the usage text and end with the line `- <name>: <description>`

### Requirement: The tool list is pinned by a snapshot
A test SHALL verify the complete `tools/list` answer, names, descriptions, input schemas and annotations, against an approved snapshot, so that a change of the contract an agent sees shows up in review.

#### Scenario: Three tools
- **WHEN** a client lists the tools
- **THEN** the names are exactly `list_pages`, `search_docs` and `read_page`, in this order, and the answer equals the snapshot

### Requirement: Protocol behaviour is tested through a client
Tests SHALL call each tool through a real MCP client with real arguments and assert the exact text, and SHALL cover the error cases.

#### Scenario: One call per tool
- **WHEN** `list_pages`, `search_docs` and `read_page` are called with arguments
- **THEN** each result is not an error and its text equals the expected text

#### Scenario: Unknown tool
- **WHEN** a tool that does not exist is called
- **THEN** the call fails with the protocol error code `-32602` and a message containing `Unknown tool: 'nope'`

#### Scenario: Limit as a string
- **WHEN** `search_docs` is called with `limit` as the string `"2"`
- **THEN** the call is accepted and answers as with the number 2

#### Scenario: Unknown source
- **WHEN** a tool is called with a source name that is not loaded
- **THEN** the result is not an error and names the loaded sources

### Requirement: The native binary is smoke tested before a package is published
`scripts/smoke-mcp.ps1` SHALL start a published executable in an empty temporary directory, send `initialize`, `notifications/initialized`, `tools/list` and a `tools/call` of `list_pages`, close stdin, and fail with a non-zero exit code and a message unless every stdout line is a JSON-RPC object, the tool names are exactly `list_pages`, `read_page` and `search_docs`, the `list_pages` result is not an error, and the process exits with code 0 within 5 seconds after stdin closed. Every read SHALL have a timeout. The script SHALL not need network. The `pack` job of the release workflow SHALL run it after `Pack` for the `win-x64`, `linux-x64` and `osx-arm64` packages, and not for `any` and `pointer`.

#### Scenario: Healthy binary
- **WHEN** the script runs against a correct executable
- **THEN** it prints `SMOKE OK` and exits with 0

#### Scenario: Output that is not JSON-RPC
- **WHEN** the executable prints a line to stdout that is not a JSON-RPC object
- **THEN** the script exits with 1 and shows the line

#### Scenario: Wrong tool list
- **WHEN** the tool list differs from the three expected names
- **THEN** the script exits with 1 and shows both lists

#### Scenario: Hanging server
- **WHEN** the executable does not answer within the read timeout
- **THEN** the script exits with 1 instead of blocking

