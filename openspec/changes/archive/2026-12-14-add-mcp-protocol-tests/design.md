## Context

`McpSetup` wired everything, including the stdio transport and `ActiveSources` from the working directory, so a test could not start the server over anything else. The tools are registered with `WithTools<T>()`, the SDK is `ModelContextProtocol` 2.4.1, the binary is Native AOT.

## Goals / Non-Goals

**Goals:** pin the protocol contract with tests; fix the four defects; catch a broken native binary before a package is published.

**Non-Goals:** HTTP transport, resources or prompts, a changed tool output format, treating an unknown source as a tool error (it stays a normal text answer).

## Decisions

- **`AddSnotraMcpServer` extension.** It registers the `McpServerOptions` configuration, the three tools and the request filter, and returns the `IMcpServerBuilder`. `McpSetup` adds `.WithStdioServerTransport()`; the test adds `.WithStreamServerTransport(input, output)` and registers a fake `ActiveSources` and `DocumentationLibrary`. Production and test share the exact tool list, options and filter.
- **Required arguments by a call-tool filter.** `RequestContext<CallToolRequestParams>.Server.ServerOptions.ToolCollection` gives the matched tool; its `ProtocolTool.InputSchema` is a `JsonElement`, and the filter compares its `required` array with the keys of the request arguments before calling `next`. No reflection, no schema library, AOT safe. The text is `<tool> needs the argument 'a'.` or `<tool> needs the arguments 'a', 'b'.` (schema order), returned as `isError: true` so the agent sees it as a tool result and can correct the call. A tool that is not found is passed on, so the SDK keeps answering `-32602 Unknown tool`.
- **Annotations.** All tools only read: `ReadOnly`, `Idempotent`, not `Destructive`. `OpenWorld` is true for `read_page` only: for the `negotiated` kind `DocumentationLibrary.PageTextAsync` fetches the page from the documentation site when it is not cached, whereas `list_pages` and `search_docs` read only the local cache. The `llms`, `docfx` and `html` kinds read from the cache, so `true` is the honest upper bound.
- **Line endings in `OutputLimit.Truncate`.** Every tool return goes through it, so it normalises with `ReplaceLineEndings("\n")` before the length check. The early returns that were plain strings (unknown source, no sources, empty query, no hit, page not found) now go through it too: their texts include page paths, headings and source names that can carry a `\r` from a cached file or from the agent's own argument. `StringBuilder.AppendLine` stays as it is. Cached pages keep their own endings on disk; only the output is normalised.
- **Server version.** `McpServerOptions.ServerInfo = { Name = "Snotra", Version = VersionInfo.Version }` next to `ServerInstructions`. `VersionInfo.Version` is generated at build time from the informational version with the `+<commit>` suffix cut off (already used for the HTTP user agent), so no reflection over assembly attributes is needed and `<Version>` stays under release-please.
- **Tool list as a Verify snapshot.** The `ProtocolTool`s of `tools/list` are serialised with the SDK's `McpJsonUtilities.DefaultOptions` (indented, relaxed escaping) and verified as `json`. Names, descriptions, input schemas and annotations are the contract an agent sees; a change shows in review. The version is not in the snapshot; it is asserted by shape and against `VersionInfo.Version`.
- **Smoke script.** `scripts/smoke-mcp.ps1` (PowerShell 7) starts the executable in an empty temp directory with `SNOTRA_HOME` inside it, so there is no `.snotra.json`, no source and no network: `list_pages` answers `No sources are loaded...`, which is not an error. It collects responses by id, because the server answers concurrently and the order of responses is not the order of requests. Every read has a timeout; after stdin closes the process has 5 seconds to exit, and what is left on stdout must still be JSON-RPC. An optional `-Url` passes a site URL (a background refresh then needs network, a failure is only logged).
- **Release workflow.** The `pack` job runs the script after `Pack` for `win-x64`, `linux-x64` and `osx-arm64` against `src/Snotra/bin/Release/net10.0/<rid>/publish/Snotra[.exe]`; `dotnet pack -r <rid>` publishes there. `any` and `pointer` are not native binaries. A failing smoke test stops the job before the artifact upload and so before `publish`.

## Risks / Trade-offs

- The workflow step cannot be run locally → the script is run against a fresh local native publish, including failing runs.
- The snapshot changes with every wording change of a tool description → intended; that is the point.
- `OpenWorld` of `read_page` is true even when a source reads from the cache only → a hint must not under-claim.
