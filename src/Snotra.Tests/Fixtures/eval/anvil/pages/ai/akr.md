---
url: /ai/akr.md
---
# AKR

[AKR](https://github.com/st0o0/akr) is an MCP server that gives AI agents fast, token-efficient access to Akka.NET source code and documentation. Instead of guessing APIs or hallucinating method signatures, agents can look up the actual source.

## Why it matters

AI agents frequently hallucinate .NET APIs — inventing methods that don't exist, using wrong parameter types, or mixing up overloads. AKR eliminates this by giving the agent direct read access to the Akka.NET source tree.

## What it provides

AKR exposes 38 MCP tools across these groups:

| Group | Tools | What they do |
|-------|-------|-------------|
| Source Intelligence | `lookup_type`, `type_members`, `find_implementations`, ... | Look up types, members, hierarchy in source |
| Documentation | `docs_search`, `docs_example` | Search getakka.net docs and examples |
| Version Comparison | `source_diff`, `migration_guide` | Compare APIs across Akka.NET versions |
| Config & Hosting | `config_reference`, `hosting_extensions`, ... | Explore HOCON config and Hosting APIs |
| Streams | `stream_stages`, `graph_dsl_operators`, ... | Discover stream stages and operators |
| Persistence | `journal_plugins`, `snapshot_plugins`, ... | Explore persistence providers |

## How it works

1. On the first tool call, AKR fetches the latest release archive from each covered Akka.NET repo
2. Archives are extracted to `~/.akr/sources/{repo}/{version}/`
3. All subsequent calls use the local cache — no network requests
4. Tools search the cached source with regex and text parsing

No GitHub token needed. No decompilation. Native AOT compiled for fast startup.

## Setup

AKR is a dotnet local tool. Both project templates ship it already (declared in `.config/dotnet-tools.json` and registered in `.mcp.json`). To add it to an existing repository that works with Akka.NET, run `dotnet tool install akr`; the manifest entry looks like this:

```json
{
  "tools": {
    "akr": { "version": "0.1.1", "commands": ["akr"] }
  }
}
```

And `.mcp.json` registers it as an MCP server (the templates also set `alwaysLoad`):

```json
{
  "mcpServers": {
    "akr": {
      "command": "dotnet",
      "args": ["tool", "run", "akr"],
      "alwaysLoad": true
    }
  }
}
```

Claude Code, VS Code, and Cursor discover `.mcp.json` automatically.

## Example usage

An agent working on a persistent actor can:

```
lookup_type(type: "ReceivePersistentActor")
  → sees all methods, their signatures, base classes

type_members(type: "ReceivePersistentActor")
  → sees Persist, PersistAll, SaveSnapshot, etc.

docs_example(topic: "persistence", language: "csharp")
  → gets working code examples from getakka.net
```

No guessing. No hallucinating. The agent sees the actual API.
