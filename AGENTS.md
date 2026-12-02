# snotra

## Project

snotra - documentation sources for AI agents. Point it at a documentation site and it serves that
documentation from one local cache through an MCP server with tools to list, search and read pages.
Enforcement of the Anvil conventions lives in the Anvil Claude Code plugin, not here.

Sister tool to [akr](https://github.com/st0o0/akr), which is the model for structure,
packaging, tests and release.

## Conventions reference

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.
- Terp is the foundation library: use it before hand-rolling hosting or backoff. Rules: https://anvil.st0o0.net/terp/usage, API index: https://terp.noneedconcept.org/llms.txt

Below are snotra-specific extensions and overrides. When a rule here conflicts with Anvil, this file wins.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

### Terp

- Use Terp before hand-rolling hosting, actor registration, actor lookup or backoff; check `https://terp.noneedconcept.org/llms.txt` before adding a helper.
- Configure the host with one `XxxSetup : ISetup<TTarget>` per concern, listed explicitly via `builder.Setups().Add<T>()` / `app.Setups().Add<T>()`; no registrations dumped in `Program.cs`.
- Servus and Servus.Akka are retired: never add them to a project.

Details: `/terp/usage/`.

## Language

All code, specs, docs, and communication in English.

## Solution structure

```
src/
  snotra.slnx
  Snotra/                          # Everything: MCP server, tools, source cache
    Configuration/                 # Options, AddSnotraCore, mode setups (server, refresh)
    Models/                        # Plain records
    Parsing/                       # llms.txt, toc, sitemap, robots.txt and markdown parsers
      Html/                        # HTML to markdown conversion (AngleSharp parser, own walker)
    Sources/                       # IDocSource, kind factory, store, registry, conditional fetcher, prober, refresher
      Kinds/<Kind>/                # One folder per source kind (Llms, Docfx, Negotiated, Html)
    Lookup/                        # Library, search, section index, path suggestions
    Tools/
  Snotra.Tests/                    # Unit tests (xUnit v3)
```

## Architecture guardrails

- **Single project.** Everything in one project, no abstraction layers without a second user.
- **Two modes, one composition.** The server and `snotra refresh` are built from the same host builder and
  `SnotraServices.AddSnotraCore`; each mode adds its own Terp setup on top (server: MCP + refresh service,
  refresh: HTTP side). Types are constructor-injected, no static factories.
- **Generic by data.** No source is special-cased in code. A site is served by the source kind that fits its
  protocol, not by its name.
- **Polite mirroring.** The `html` kind honours robots.txt and a page cap; converter noise rules are data in `HtmlNoise`, never site names.
- **Token-efficient.** List and search return titles and short excerpts, full pages on demand.
- **Native AOT.** JSON through source generators, no reflection, no assembly scanning, XML through `XmlReader`;
  MCP tools are registered explicitly.
- **Distributed as dotnet tool.** `dotnet tool install --global Snotra`.

## Build & test

All commands run from repo root (never cd into src/):

```powershell
dotnet build src/snotra.slnx
dotnet format src/snotra.slnx --verify-no-changes
```

Tests are xUnit v3 on Microsoft.Testing.Platform. Run the whole solution with
`dotnet test --solution snotra.slnx` from `src/`; run a single test project with `dotnet run --project <path>`:

```powershell
dotnet run --project src/Snotra.Tests/Snotra.Tests.csproj
```

**NSubstitute** for mocking plain interfaces. **Verify** for snapshot testing.
`MockFileSystem` and `FakeTimeProvider` instead of temp directories and real clocks.

## Versioning

Version 0.x - breaking changes are fine without migration code or compatibility shims.
Managed by release-please; never edit `<Version>` in `src/Directory.Build.props`.

## Conventions

Central package management, `TreatWarningsAsErrors`, `.editorconfig` and Slopwatch rules follow Anvil.

- Versions only in `src/Directory.Packages.props`.
- Target framework: net10.0.
- **Slopwatch** runs as a PostToolUse hook on every edit (zero tolerance for new slop).
- **Git: never `git push`**, the user pushes. Conventional Commits, single-line message.
