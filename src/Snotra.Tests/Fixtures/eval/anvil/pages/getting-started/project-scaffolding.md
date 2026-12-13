---
url: /getting-started/project-scaffolding.md
---

# Project Scaffolding

Every new project starts from one of the template repositories. They include the root-level files, CI workflows, and tooling described below - so you get a working setup without manual assembly.

## Template repositories

| Template | Use for | Create |
|----------|---------|--------|
| [dotnet.application](https://github.com/st0o0/dotnet.application) | Services, APIs, Akka.NET apps with Docker | "Use this template" on GitHub |
| [dotnet.library](https://github.com/st0o0/dotnet.library) | NuGet packages | "Use this template" on GitHub |

Both are GitHub template repositories. Click "Use this template" to create a new repo with the full structure, then rename `ProjectName` to your actual project name.

::: tip
Always start from a template. Do not create a new repo from scratch and copy files over - the templates carry CI, release automation, commit linting, and security scanning that are easy to miss.
:::

## What the templates include

### Root-level files

```text
repo/
  .claude/
    settings.json
  .config/
    dotnet-tools.json
  .github/
    workflows/
  .slopwatch/
    baseline.json
  src/
    global.json
    ProjectName.slnx
    ProjectName/
      PublicAPI.Shipped.txt         # library template only
      PublicAPI.Unshipped.txt       # library template only
    Directory.Build.props
    Directory.Packages.props
    .editorconfig                   # Microsoft default + lf, final newline
  .editorconfig                     # small root file: charset, line endings, indentation
  .mcp.json
  .snotra.json
  CLAUDE.md
  commitlint.config.mjs
  Dockerfile                        # application template only
  docker-compose.yml                # application template only
  release-please-config.json
  .release-please-manifest.json
  renovate.json
```

### CI and automation (pre-configured)

| File | Purpose |
|------|---------|
| `commitlint.config.mjs` | Enforces [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, etc.) |
| `release-please-config.json` | Automatic versioning and changelog from commit messages |
| `renovate.json` | Automated dependency updates via Renovate |

The CI workflows call reusable workflows from [github-workflows](https://github.com/st0o0/github-workflows). See [GitHub Actions](../ci/github-actions) for details.

## Solution format: .slnx

Use the `.slnx` XML solution format. It is human-readable, diff-friendly, and avoids the GUID noise of `.sln`.

```xml
<Solution>
  <Folder Name="/src/">
    <Project Path="ProjectName/ProjectName.csproj" />
    <Project Path="ProjectName.Core/ProjectName.Core.csproj" />
  </Folder>
</Solution>
```

## Directory.Build.props

Shared properties for every project in the tree.

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

## Central Package Management

Versions live in `Directory.Packages.props`. Project files reference packages without versions.

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Akka" Version="1.5.0" />
    <PackageVersion Include="xunit.v3" Version="1.0.0" />
  </ItemGroup>
</Project>
```

::: tip
Use `dotnet add package` / `dotnet remove package` rather than editing XML by hand. Use shared version properties for related packages that must move together.
:::

## global.json

Pin the SDK so every machine and CI runner builds with the same version. Place it in `src/` next to the solution file.

```json
{
  "sdk": {
    "version": "10.0.100",
    "rollForward": "latestFeature"
  },
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

The `test` section switches `dotnet test` to the Microsoft.Testing.Platform mode of the .NET 10 SDK, so `dotnet test --solution` runs the xUnit v3 test projects (see [Build Pipeline](../ci/build)).

## .editorconfig

The templates ship two `.editorconfig` files. The root `.editorconfig` is small: it sets charset, line endings and indentation for non-C# files (JSON, YAML, `.slnx`, Markdown). `src/.editorconfig` defines code style and naming rules, enforced by `dotnet format` in CI. It is Microsoft's default file, exactly as `dotnet new editorconfig` generates it, with three additions:

```ini
end_of_line = lf
insert_final_newline = true
dotnet_separate_import_directive_groups = false
```

Both keep the file consistent with `.gitattributes` (`eol=lf`), so `dotnet format` gives the same result on Windows and in CI. The third setting keeps `using` blocks contiguous instead of putting a blank line between every namespace group. There are no custom style or naming rules: do not add any, and do not raise or lower severities.

::: danger Never modify .editorconfig to silence warnings
The file defines the project's rules. Fix the code to match it. Changing a rule to make a warning disappear defeats the purpose of having one.
:::

## Public API (libraries only)

NuGet libraries pin their public API with `Microsoft.CodeAnalysis.PublicApiAnalyzers`. The `dotnet.library` template references it in the library project (`PrivateAssets="all"`, so it does not become a dependency of the package); the application template does not use it. The analyzer compares the public surface with two text files next to the `.csproj`, both starting with `#nullable enable`:

| File | Content |
|------|---------|
| `PublicAPI.Shipped.txt` | The API of the last release (the baseline) |
| `PublicAPI.Unshipped.txt` | Changes since that release |

* **Adding a member:** the build fails with RS0016 until the member is listed in `PublicAPI.Unshipped.txt`. Use the IDE code fix or `dotnet format analyzers <project> --diagnostics RS0016`.
* **Removing or changing a shipped member:** RS0017 fires. This is a breaking change: list the old line in `PublicAPI.Unshipped.txt` with the prefix `*REMOVED*`, add the new signature if there is one, and commit with `feat!` / `fix!` (see the release automation above).
* **Release:** move the `PublicAPI.Unshipped.txt` entries to `PublicAPI.Shipped.txt` (dropping `*REMOVED*` lines together with the entries they remove) and leave only the header behind.

The build stays at 0 warnings, so a forgotten entry fails CI. Do not suppress the rules and do not edit `.editorconfig` to silence them. This replaces API snapshot tests (Verify with PublicApiGenerator): the analyzer needs no test project and fails at compile time.

## Local tools

Declare tools in `.config/dotnet-tools.json` so everyone (and CI) uses the same versions.

```json
{
  "version": 1,
  "isRoot": true,
  "tools": {
    "slopwatch.cmd": { "version": "0.5.0", "commands": ["slopwatch"] },
    "akr": { "version": "0.1.1", "commands": ["akr"] }
  }
}
```

Restore with `dotnet tool restore`. `dotnet format` ships with the SDK, so it needs no manifest entry.

### AKR (Akka.NET source intelligence)

[AKR](https://github.com/st0o0/akr) is an MCP server that gives AI agents fast, token-efficient access to Akka.NET source code and documentation. It resolves the latest Akka.NET versions automatically, supports version pinning and cross-version comparison, and caches sources locally.

Both templates ship AKR: the `akr` local tool is declared in `.config/dotnet-tools.json` (see above) and registered in `.mcp.json` next to `snotra` (see [AKR](../ai/akr)). Repositories created before the templates shipped it may not have it yet; add it the same way (`dotnet tool install akr`). The templates' `.mcp.json`:

```json
{
  "mcpServers": {
    "akr": {
      "command": "dotnet",
      "args": ["tool", "run", "akr"],
      "alwaysLoad": true
    },
    "snotra": {
      "command": "snotra",
      "args": [],
      "alwaysLoad": true
    }
  }
}
```

`.snotra.json` lists the documentation sources the `snotra` MCP server serves to agents (Anvil, plus Terp where it is used). A source can be any documentation site (kinds `llms`, `docfx`, `negotiated`, `html`); see the [snotra README](https://github.com/st0o0/snotra).

Claude Code, VS Code and Cursor discover `.mcp.json` automatically — no additional setup needed.

## Slopwatch (LLM anti-cheat)

The templates ship with [Slopwatch](https://github.com/Aaronontheweb/dotnet-slopwatch) pre-configured; strict mode is enforced by running it with `--fail-on warning`. It detects shortcuts that make builds pass without solving the underlying problem — disabled tests, warning suppression, empty catch blocks, arbitrary delays, and CPM bypasses.

### What's included

| File | Purpose |
|------|---------|
| `.config/dotnet-tools.json` | Slopwatch as a local tool |
| `.slopwatch/baseline.json` | Empty baseline for a fresh project (schema `version` 2, `entries` list) |
| `.claude/settings.json` | Claude Code hook that validates every edit (hook mode fails on warnings too) |
| `.github/workflows/ci.yml` | `slopwatch: true` enables it in the reusable workflow |

### Claude Code hook

The hook runs `slopwatch analyze --hook` after every file edit in a Claude Code session. If it flags an issue, the edit is blocked and Claude sees the error immediately.

### CI gate

The reusable `dotnet-ci.yml` workflow from [github-workflows](https://github.com/st0o0/github-workflows) has Slopwatch built in. The templates enable it with `slopwatch: true`. It runs `dotnet slopwatch analyze -d . --fail-on warning` in the lint job on every pull request.

::: danger Never update the baseline to pass CI
If Slopwatch flags something, fix the code. Only update `.slopwatch/baseline.json` when a third-party library forces a pattern, and document why in a code comment.
:::
