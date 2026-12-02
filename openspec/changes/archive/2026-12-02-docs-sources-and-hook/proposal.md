> **Note 2026-12-02:** the hook and rule-manifest parts of this change were removed again by change `source-kinds`; snotra is now a pure lookup tool. The text below is kept as history.
>
> **Archive note:** the capabilities `rule-manifest` and `hook-mode` were dropped from this change's spec deltas before archiving, so they are not synced into `openspec/specs/`. The remaining deltas were trimmed to what the code does today (no rule manifest file, no hook; file names belong to the source kind).

## Why

Agents treat the Anvil conventions and the Terp docs as optional reading: across 123 analysed sessions almost no C# edit was preceded by a lookup, and subagents practically never looked anything up. A prototype hook in the Anvil repo (`hooks/anvil.mjs`) proved that rejecting the first edit per topic and handing over the matching page fixes this, but it is a Node script with the page mapping hard-coded for one site. snotra turns that into a generic tool: any documentation site with `llms.txt` becomes a lookup source, and any site that also publishes a rule manifest becomes an enforced source.

## What Changes

- Add a source model: sources are documentation sites named in a project file `.snotra.json` (and optionally as command line arguments in server mode)
- Add a local cache per source (`llms.txt`, `llms-full.txt`, pages, rule manifest) with conditional refresh
- Add three MCP tools: `list_pages`, `search_docs`, `read_page`
- Add a rule manifest format (`llms-rules.json` at the site root) that maps pages to file globs and content patterns
- Add a hook mode: `snotra hook start`, `snotra hook gate`, `snotra hook reset`, speaking the Claude Code hook JSON protocol on stdin and stdout
- Add `snotra refresh` to fill or update the cache outside a session
- Parity with the prototype: the same live test (session plus subagent in a scratch repository) passes with snotra in place of `anvil.mjs`

## Capabilities

### New Capabilities
- `source-registry`: Which documentation sources a project uses, read from `.snotra.json` and command line arguments
- `source-cache`: Fetching, storing and refreshing a source's files on disk
- `lookup-tools`: MCP tools to list, search and read pages across sources
- `rule-manifest`: The `llms-rules.json` format and how rules are matched against a file edit
- `hook-mode`: The `snotra hook` commands for session start, edit gate and reset

### Modified Capabilities

## Impact

- `src/Snotra/`: new folders `Sources/`, `Rules/`, `Hook/`, `Tools/`; `Program.cs` gains command dispatch before the host is built
- `src/Snotra/Configuration/McpSetup.cs`: registers the source services and the three tools
- `src/Snotra.Tests/`: tests for every capability, snapshot tests for tool output and hook output
- Outside this repository, after this change: the Anvil site publishes `llms-rules.json`; the Anvil plugin calls `snotra hook` in place of `node hooks/anvil.mjs`; projects add `.snotra.json` and a `snotra` entry in `.mcp.json`
