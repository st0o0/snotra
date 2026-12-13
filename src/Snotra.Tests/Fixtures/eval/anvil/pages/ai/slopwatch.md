---
url: /ai/slopwatch.md
---
# Slopwatch

[Slopwatch](https://github.com/Aaronontheweb/dotnet-slopwatch) is an LLM anti-cheat tool. It detects shortcuts that make builds pass without solving the underlying problem — the kind of shortcuts AI agents are especially prone to.

## What it catches

| Rule | What it detects |
|------|----------------|
| Disabled tests | `[Fact(Skip=...)]`, commented-out test bodies, `Assert.True(true)` |
| Warning suppression | `#pragma warning disable` without justification, `SuppressMessage` added to pass CI |
| Empty catch blocks | `catch { }` or `catch (Exception) { }` with no handling |
| Arbitrary delays | `Task.Delay` or `Thread.Sleep` used as a "fix" for race conditions |
| CPM bypasses | Package versions added directly to `.csproj` instead of `Directory.Packages.props` |

## How it runs

Slopwatch operates at two levels:

### Claude Code hook (real-time)

The templates include a Claude Code hook in `.claude/settings.json` that runs `slopwatch analyze --hook` after every file edit. Hook mode fails on warnings as well as errors. If Slopwatch flags an issue, the edit is blocked and Claude sees the error immediately — before it can build on top of the bad change.

### CI gate (pull requests)

The reusable `dotnet-ci.yml` workflow from [github-workflows](https://github.com/st0o0/github-workflows) runs `dotnet slopwatch analyze -d . --fail-on warning` in the lint job. PRs with Slopwatch violations cannot be merged.

## Configuration

Strictness comes from the command line, not from a config file. Slopwatch 0.5.0 has no setting for rule severities, enabled flags, minimum severity or excludes. Each rule has a fixed default severity, and `--fail-on` decides which severities fail the run. The default is `--fail-on error`, which lets warnings pass, so every documented command uses `--fail-on warning`.

| Rule | Default severity |
|------|------------------|
| SW001 Disabled tests | error |
| SW002 Warning suppression | warning |
| SW003 Empty catch blocks | error |
| SW004 Test timeout jiggling (`Task.Delay`, `Thread.Sleep`) | warning |
| SW005 Project file slop (`NoWarn` additions, `TreatWarningsAsErrors` disabled, `Nullable` disabled) | warning |
| SW006 CPM version overrides | error |
| SW021 `dynamic` keyword | error |

Rules SW007 to SW020 do not exist in 0.5.0. Run `dotnet slopwatch list-rules` to see the current set.

The templates ship only a baseline:

```
.slopwatch/
  baseline.json     # Empty baseline for a fresh project (schema version 2)
```

An optional `.slopwatch/config.json` is the only config file Slopwatch reads. It holds path-based and global suppressions (each with a justification of at least 20 characters) and a `generatedCode` section. The templates do not ship one. Exclude patterns can only be passed with `--exclude`; `obj`, `bin`, `.vs` and `.git` are excluded by default.

::: warning No slopwatch.json
Earlier templates contained `.slopwatch/slopwatch.json` ("all rules at error severity"). Slopwatch never read that file, so it had no effect. Delete it if your project still has one.
:::

::: danger Never update the baseline to pass CI
If Slopwatch flags something, fix the code. Only update `.slopwatch/baseline.json` when a third-party library forces a pattern, and document why in a code comment.
:::

## Why it exists

AI agents optimize for making the build green. That's their reward signal. Without guard rails, they will:

* Skip a failing test instead of fixing it
* Suppress a warning instead of addressing the root cause
* Add a `Task.Delay(1000)` instead of fixing a race condition
* Catch and swallow an exception instead of handling it

Slopwatch turns these shortcuts into build failures. The agent can't take the easy path because the easy path doesn't compile.
