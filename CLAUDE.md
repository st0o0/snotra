# CLAUDE.md

@AGENTS.md

## Workflow

Changes go through OpenSpec: `/opsx:explore` to think - `/opsx:propose` to create
a change (proposal/design/specs/tasks) - `/opsx:apply` to implement - `/opsx:archive`.
Implementation is TDD.

## Skill routing

### Plugin skills

- C# coding: `dotnet-skills:csharp-coding-standards`, `dotnet-skills:csharp-type-design-performance`
- Testing: `dotnet-skills:snapshot-testing`
- Project structure: `dotnet-skills:project-structure`, `dotnet-skills:package-management`
- DI / Config: `dotnet-skills:microsoft-extensions-dependency-injection`, `dotnet-skills:microsoft-extensions-configuration`
- Serialization: `dotnet-skills:serialization`
- AOT: `dotnet-upgrade:dotnet-aot-compat`, `dotnet-skills:aot-trimming`
- Quality: `dotnet-skills:slopwatch`, `dotnet-skills:crap-analysis`

### Quality gate

Slopwatch runs automatically on every edit (PostToolUse hook). If it flags an issue,
fix the underlying problem - never suppress the warning or disable the check.

After any code change, run `dotnet slopwatch analyze -d . --fail-on warning` from the repo root to
verify (strict mode: warnings fail too; the default `--fail-on error` lets warnings pass).
