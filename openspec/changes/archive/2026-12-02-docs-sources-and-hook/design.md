## Context

The reference behaviour is `D:\GIT\anvil\hooks\anvil.mjs` (Anvil repository, `hooks/anvil.mjs`). It was live-tested on 2026-12-02 with Claude Code 2.1.331: `SessionStart` and `SubagentStart` context reaches the main session and subagents, and a `PreToolUse` deny on `Edit|Write|MultiEdit` is honoured in both. Not tested: the experimental Code Mode, where edits are made from scripts.

akr is the structural model: single project, Terp setups, `System.IO.Abstractions`, `TimeProvider`, typed `HttpClient`, JSON source generators, explicit tool registration, Native AOT, dotnet tool packaging.

Both first sources publish `llms.txt` and `llms-full.txt` (Anvil 109 KB, Terp 144 KB). Verified on 2026-12-02: both serve per-page `.md` files with weak ETags, `llms.txt` links pages as site-relative `/path.md`, and `llms-full.txt` separates pages with a front matter block `---` / `url: /path.md` / `---`. Neither site has `llms-rules.json` yet.

## Goals / Non-Goals

**Goals:**
- One cache that both the MCP server and the hook read
- A hook that is fast, offline and cannot block a session by failing
- No source-specific code: Anvil and Terp are configuration and published data
- Behavioural parity with the prototype for the Anvil rules

**Non-Goals:**
- Checking the code that was written (analyzers, architecture tests, Slopwatch do that)
- Sites without `llms.txt`, crawling, HTML scraping
- Embeddings, vector search, a persistent search index
- Hook events beyond start, gate and reset

## Decisions

### Two entry points in one binary, dispatched before the host exists
`snotra` with no command builds the generic host and runs the MCP server, as akr does. `snotra hook <event>` and `snotra refresh` are dispatched in `Program.cs` before any host is built. The hook runs on every edit, so it must not pay for host start-up, DI or logging configuration. Alternative considered: a second tool package for the hook. Rejected, two installs and two versions for one cache.

### `.snotra.json` at the repository root is the single place a project names its sources
```json
{ "sources": [ { "name": "anvil", "url": "https://anvil.st0o0.net" }, { "name": "terp", "url": "https://terp.noneedconcept.org" } ] }
```
The hook has no command line of its own that a project controls, so arguments alone cannot serve both faces. The file is found by walking up from the working directory to the repository root. Its presence is also the opt-in: no file, no hook behaviour. This replaces the prototype's opt-in ("AGENTS.md mentions anvil.st0o0.net"). Server mode additionally accepts URLs as arguments, which are added to the file's sources for that run.

### Cache layout under the user profile, one folder per host
`~/.snotra/sources/<host>/` holds `llms.txt`, `llms-full.txt`, `llms-rules.json` when the site has one, `pages/<path>.md` and `meta.json` (ETag and fetch time per file). Refresh uses conditional requests and a 24 hour freshness window, with `TimeProvider` for testability. Same shape as akr's `~/.akr/sources/`.

### The hook never fetches
If a source is not cached, the hook treats it as absent, logs that, and lets the edit through. Filling the cache is the job of the MCP server at start (in the background) and of `snotra refresh`. Alternative considered: fetch on first use inside the hook. Rejected, it would put network latency and failure modes on the edit path.

### Page text comes from per-page markdown when the site has it, otherwise from `llms-full.txt`
`llms.txt` lists pages with URLs. If a linked `.md` exists it is cached as the page. If not, the page is cut out of `llms-full.txt` by its `url:` front matter block (the form vitepress-plugin-llms writes), with the page title heading as a second fallback. This keeps sites usable whichever of the two a generator produces.

### Rule manifest: `llms-rules.json`, published by the site next to `llms.txt`
```json
{
  "version": 1,
  "notice": "Anvil is binding for all C# in this repository.",
  "rules": [
    { "id": "streams", "pages": ["/akka/streams.md"], "paths": ["**/*.cs"], "patterns": ["(?<![.\\w])(Source|Flow|Sink)\\s*[.<]", "SelectAsync"] },
    { "id": "csharp", "pages": ["/csharp/coding-standards.md", "/csharp/type-design.md"], "paths": ["**/*.cs"] },
    { "id": "terp", "pages": ["/terp/usage.md"], "paths": ["**/*.cs"], "patterns": ["\\bTerp\\b"], "atStart": true, "requires": { "packages": ["Terp"] } }
  ]
}
```
A rule applies to an edit when the file matches one of `paths` and, if `patterns` is given, the existing file text plus the incoming text matches one of them. `atStart` rules are delivered with the start notice. `requires.packages` restricts a rule to repositories whose `Directory.Packages.props` references one of the packages. The mapping lives with the documentation so twelve projects do not carry twelve copies. A source without the file is lookup only. Regular expressions are compiled with a match timeout and without backtracking where the pattern allows it.

### Gate behaviour is the prototype's: deny once per rule per context, then never again
State is one small file per session and agent id under the cache root (`<cache root>/state/<session_id>__<agent_id or main>.json`), listing delivered pages (source plus page path). Delivery is tracked per page, not per rule: a manifest expresses 'by file name or by content' as two rules that share pages, and a page must never be handed over twice in one context. A rule is due when it applies and at least one of its pages is undelivered; only the undelivered pages are sent. An edit that hits undelivered rules is denied with `permissionDecision: "deny"` and a reason that contains the pages. All due rules for one edit are delivered in a single denial. `reset` (wired to `PreCompact`) and a start event with source `compact` or `clear` drop the state, because the pages have left the context. Pages of `atStart` rules count as delivered once the start notice has been sent.

### Hook output is built with source-generated JSON, never by string concatenation
Page text contains quotes, backslashes and code. The hook input and output types go into the same `JsonSerializerContext` as the cache metadata, which also keeps the binary AOT-clean.

### Search is in-memory term scoring over heading-delimited sections
Pages are split at headings; a query scores sections by term frequency with a boost for heading matches and returns the best sections with source, page, heading and a short excerpt. The whole corpus for two sources is about 250 KB, which needs no index on disk. Alternative considered: BM25 with a persisted index, as some existing llms.txt servers do. Deferred until a real corpus is too slow.

### Fail open, and say so in a log
Every hook command is wrapped: an exception writes one line to `~/.snotra/hook.log` and exits 0 with no output. The same log records each decision (session, agent, file, rules denied or allowed), which is what made the prototype debuggable.

## Risks / Trade-offs

- [Edits made through shell redirection or, possibly, Code Mode scripts bypass the gate] → the start notice asks for Edit/Write; a follow-up change adds a `REPL` matcher once Code Mode behaviour is verified. Build-time checks stay the backstop.
- [Patterns in a manifest are regular expressions from a remote site] → only sources the project lists are loaded, patterns run with a timeout, and a pattern that fails to compile disables its rule and is logged.
- [A stale cache delivers outdated rules] → 24 hour freshness in server mode and `snotra refresh`; the hook log shows the fetch time of what it delivered.
- [A denial costs one extra turn per topic] → measured in the prototype at one retry per topic per context; accepted, that retry is the mechanism.
- [Start-up time of a .NET process on every edit] → Native AOT and no host in hook mode; a task measures cold start and fails the change above 150 ms on the development machine.

## Migration Plan

1. Ship snotra with lookup and hook, tested against fixture sources.
2. Generate `llms-rules.json` in the Anvil docs build from the table in `anvil.mjs`.
3. Switch the Anvil plugin's `hooks.json` from `node .../anvil.mjs` to `snotra hook ...`; keep `anvil.mjs` for one release as fallback.
4. Add `.snotra.json` and the `snotra` MCP entry to the projects and both templates.

Rollback is step 3 in reverse: point the plugin back at `anvil.mjs`.

## Open Questions

- Should Terp publish its own `llms-rules.json`, or does the Terp page stay in Anvil? The prototype keeps it in Anvil.
- Is `llms-rules.json` the right file name, or should it sit under `/.well-known/`?
