## 1. Groundwork

- [x] 1.1 Verify what Anvil and Terp serve: `llms.txt`, `llms-full.txt`, per-page `.md`; record the result in `design.md` (Open Questions)
- [x] 1.2 Add fixture sources under `src/Snotra.Tests/Fixtures/` (one site with per-page markdown and a rule manifest, one with `llms-full.txt` only)
- [x] 1.3 Add `SnotraJsonContext` (source-generated) for `.snotra.json`, cache metadata, rule manifest, hook input and hook output
- [x] 1.4 Add command dispatch to `Program.cs`: no command runs the MCP host, `hook` and `refresh` run without building the host

## 2. Source registry

- [x] 2.1 Test and implement `.snotra.json` discovery by walking up from the working directory to the repository root
- [x] 2.2 Test and implement parsing: names, URLs, duplicate and invalid entries
- [x] 2.3 Test and implement merging of command line URLs in server mode

## 3. Source cache

- [x] 3.1 Test and implement the cache layout and `meta.json` with `MockFileSystem` and `FakeTimeProvider`
- [x] 3.2 Test and implement fetching with conditional requests (ETag, 304) through a typed `HttpClient`
- [x] 3.3 Test and implement the 24 hour freshness window
- [x] 3.4 Test and implement page resolution: per-page markdown first, section of `llms-full.txt` as fallback
- [x] 3.5 Implement `snotra refresh` and the background refresh at server start

## 4. Lookup tools

- [x] 4.1 Test and implement `llms.txt` parsing into pages (title, URL, description, section)
- [x] 4.2 Test and implement `list_pages` with an optional source filter; snapshot the output
- [x] 4.3 Test and implement section splitting and term scoring
- [x] 4.4 Test and implement `search_docs` with source filter and result limit; snapshot the output
- [x] 4.5 Test and implement `read_page` with an optional heading; apply the output limit
- [x] 4.6 Register the tools explicitly in `McpSetup` and write the server instructions

## 5. Rule manifest

- [x] 5.1 Test and implement manifest parsing and validation (unknown version, missing pages, bad pattern disables the rule)
- [x] 5.2 Test and implement glob matching for `paths`
- [x] 5.3 Test and implement pattern matching over existing plus incoming text, with a match timeout
- [x] 5.4 Test and implement `requires.packages` against `Directory.Packages.props`
- [x] 5.5 Port the topic table from `anvil/hooks/anvil.mjs` into a fixture manifest and assert the same classifications as the prototype's cases

## 6. Hook mode

- [x] 6.1 Test and implement hook input parsing for `SessionStart`, `SubagentStart`, `PreToolUse` and `PreCompact`
- [x] 6.2 Test and implement per session and agent state, including reset
- [x] 6.3 Test and implement `hook start`: notice plus `atStart` pages as `additionalContext`
- [x] 6.4 Test and implement `hook gate`: deny once with all due pages, allow afterwards; snapshot the output
- [x] 6.5 Test and implement fail-open behaviour and the decision log
- [x] 6.6 Test that the hook performs no HTTP call (no `HttpClient` reachable from the hook path)

## 7. Proof

- [ ] 7.1 Publish with Native AOT with zero warnings; measure hook cold start, fail above 150 ms (deferred to CI; open: no C++ build tools on the development machine, the link step cannot run locally; ILC reported no warnings; framework-dependent build measured at 131 ms median)
- [x] 7.2 Pack as tool and install from the local package
- [x] 7.3 Run the live test from 2026-12-02 (session plus subagent in a scratch repository) with `snotra hook` in project settings; the results match the prototype's
- [x] 7.4 Write `README.md` (install, `.snotra.json`, MCP entry, hook wiring, manifest format) and `e2e/E2E-TEST-PLAN.md`
- [x] 7.5 `dotnet format --verify-no-changes`, Slopwatch clean, all tests green
