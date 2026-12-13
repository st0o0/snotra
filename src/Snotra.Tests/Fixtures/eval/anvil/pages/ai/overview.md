---
url: /ai/overview.md
---
# AI Integration

Anvil is built for two audiences: **you** and **your AI agent**. The conventions are written so both can follow the same rules, in the same codebase, without drift.

## The problem

AI coding agents are powerful but stateless. Each session starts fresh — the agent doesn't know your project's conventions, your team's decisions, or the patterns you've established. Without guidance, it falls back to generic patterns that may conflict with your codebase.

## The Anvil approach

Every project scaffolded from the Anvil templates ships with four layers of AI integration:

| Layer | File | What it does |
|-------|------|-------------|
| **Conventions** | `llms.txt` | Machine-readable index of all Anvil conventions. Agents load it to understand the rules. |
| **Project context** | `CLAUDE.md` | Per-project instructions for Claude Code. Teaches the agent this specific project's tools, boundaries, and patterns. |
| **Source intelligence** | `.mcp.json` + AKR | MCP server that gives agents direct access to Akka.NET source code — no guessing, no hallucinating APIs. |
| **Guard rails** | `.claude/settings.json` + Slopwatch | Hook that validates every edit in real-time. Catches shortcuts before they reach a commit. |

## How it works in practice

```
You open a project in Claude Code
  → Claude reads CLAUDE.md → knows the conventions
  → Claude connects to AKR via .mcp.json → can look up Akka.NET source
  → You ask it to add a new actor
  → Claude follows Anvil's actor design conventions
  → Slopwatch validates every file edit in real-time
  → If Claude takes a shortcut, the hook blocks it immediately
```

## Getting started

The [project templates](../getting-started/project-scaffolding.md) ship with everything pre-configured. After creating a repo from the template:

1. Run `dotnet tool restore` to install AKR and Slopwatch
2. Open the project in Claude Code or VS Code
3. Start coding — the agent follows the conventions from the first prompt

No manual setup. No config files to write. It works out of the box.
