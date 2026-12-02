# snotra - Idea

## Problem

Conventions and library docs exist (Anvil, Terp, any other site), but agents rarely look them up.
An analysis of 123 Claude Code sessions and 1,117 subagent transcripts across three projects
(2026-12-02) showed that in sessions that edited C# almost none looked the conventions up, and
subagents practically never did. A link in `AGENTS.md` is a pull mechanism that was not pulled.

Looking things up also has to be cheap and generic: every documentation site publishes in its own
way, and an agent should not need a new tool per site.

## Solution

One small tool that takes documentation sites as input and serves them as an MCP lookup:
list, search, read, from one local cache. Any site that can be mirrored or read becomes a source;
the source kinds (`llms.txt`, DocFX, markdown negotiation, plain HTML) are the change `source-kinds`.

Enforcement, handing over the matching page before an edit, is not part of snotra. It lives in the
Anvil Claude Code plugin.

## Core principles

1. **Generic by data**: no site is special in code
2. **One cache**: every source is read from local files
3. **Token-efficient**: excerpts first, full pages on demand
4. **Native AOT**: start-up time matters for a tool that agents launch per session

## Not goals

- Checking or enforcing the code that gets written.
- Embeddings or a vector index.
- Sites that need a login or JavaScript rendering.
