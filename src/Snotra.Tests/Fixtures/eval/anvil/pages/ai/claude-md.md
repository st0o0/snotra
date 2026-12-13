---
url: /ai/claude-md.md
---
# CLAUDE.md

Every project scaffolded from the Anvil templates includes a `CLAUDE.md` file at the repository root. This file teaches Claude Code the project's conventions, tools, and boundaries from the first session.

## What it contains

A good `CLAUDE.md` for an Anvil project covers:

* **Convention reference**: URL to the Anvil docs and `llms-full.txt`
* **Project-specific patterns**: Which Akka.NET features this project uses, the domain model's key actors, the persistence backend
* **Tool instructions**: How to build, test, and run the project
* **Boundaries**: What not to do — patterns the team has explicitly decided against

## Template structure

The project templates ship with a starter `CLAUDE.md`:

```markdown
## .NET project — Anvil conventions

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.

### Build and test

- Build: `dotnet build src/ProjectName.slnx`
- Test: `dotnet test --solution src/ProjectName.slnx` (needs the `test.runner` entry in `src/global.json`); a single test project: `dotnet run --project src/ProjectName.Tests/ProjectName.Tests.csproj`
- Format: `dotnet format src/ProjectName.slnx`

### Local tools

- Restore with `dotnet tool restore`
- Slopwatch runs automatically via Claude Code hook
- AKR (optional, where the repository registers it in `.mcp.json`; the templates ship it) for Akka.NET source lookups
- snotra available via `.mcp.json` (`search_docs`, `read_page`, `list_pages`); its documentation sources are listed in `.snotra.json`

### Conventions

- Solution format: `.slnx`
- Central Package Management via `Directory.Packages.props`
- Use `dotnet add/remove package`, never edit XML by hand
- Conventional Commits enforced by commitlint
```

### .snotra.json

`.snotra.json` at the repository root lists the documentation sources snotra serves. Add the `terp` source only where Terp is used:

```json
{
  "sources": [
    { "name": "anvil", "url": "https://anvil.st0o0.net" },
    { "name": "terp", "url": "https://terp.noneedconcept.org" }
  ]
}
```

A source can be any documentation site (kinds `llms`, `docfx`, `negotiated`, `html`); see the [snotra README](https://github.com/st0o0/snotra).

## Hard rules block

Agents rarely look pages up, so the most-violated rules stand verbatim in each repository's `AGENTS.md` (or `CLAUDE.md`), directly after the conventions-reference block above. Details stay on the Anvil pages. Copy the section below and keep only the groups the repository needs:

* **Always**: every .NET repository.
* **Akka.NET**: only where `Directory.Packages.props` references an `Akka*` package.
* **API**: only where there is an ASP.NET Core / minimal API project.
* **Terp**: only where `Terp` or `Terp.Akka` is referenced. Without Akka, drop the actor rules and keep the rest.

Where the repository's own file explicitly overrides one of these rules, adapt or drop that single rule. The repository's wording stays authoritative.

```markdown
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

### Akka.NET

- Domain state lives in its own `sealed class <Actor>State` (never as fields on the actor), mutated only through `Apply(...)` overloads; reply with `GetSnapshot()`, never the state object.
- Never pass `IActorRef` as a constructor parameter; resolve actors with `Context.GetActor<TMarker>()` or `IActorRegistry`, and create actors with DI dependencies via `resolver.Props<T>()` (children: `Context.ResolveChildActor<T>(name)`).
- Use `PipeTo(Self, success:, failure:)` with a project-owned `XxxFailed(Exception Cause)` record; never `ContinueWith`.
- Akka.Streams: check the built-in stages first (for asking an actor the `.Ask<T>(actor, timeout)` stage); write a custom `GraphStage` or `SelectAsync` + `actor.Ask` only when no built-in stage does the job.
- Akka.Streams: stage lambdas use only their parameters and injected services; never close over actor fields, `Context`, `Sender` or other mutable state. A stream continues after a failing element only via Terp's `.ResumeOnError(log)`; never a silent resume strategy.
- Persistence: snapshot only `_state.GetPersistenceState()` at an interval (`LastSequenceNr % SnapshotInterval == 0`), never unconditionally; persistence DTOs are extend-only records. Never call `Persist`/`PersistAll` inside a `DeferAsync` callback: the events are written, but commands are no longer stashed and the actor stops processing commands afterwards.
- A backoff supervisor is optional; if a persistent actor is wrapped, use `BackoffOnStop`, never `BackoffOnFailure`; shard and region entities are never wrapped.
- Actors log with `ILoggingAdapter` (`Context.GetLogger()`), never `ILogger`; test actors with `TestProbe`s and never mock actors.

Details: `/akka/actor-design/`, `/akka/state-management/`, `/akka/messaging/`, `/akka/persistence/`, `/akka/streams/`, `/akka/supervision/`, `/akka/cluster/`, `/testing/actor-testing/`, `/observability/logging/`.

### API

- One static `{Feature}ApiEndpoints` class per feature with one `Map{Feature}Api(this WebApplication app)` method; the group root route is `"/"`, never `""`.
- Endpoint handlers are inline lambdas; `private static` handler methods and method group references (`MapGet("/", HandleList)`) are prohibited.
- A handler resolves the actor from `IActorRegistry`, asks it, and switches on the response to an `IResult`; no business logic in the lambda.
- API request/response records are separate from domain messages and mapped only through `ToApi()` / `ToMessage()` / `ToCommand()` extensions.
- API enums serialize as integers: no global `JsonStringEnumConverter`; handlers reject `Unknown` before mapping.
- Options: `AddOptions<T>().Bind(section).ValidateOnStart()` with a dedicated `IValidateOptions<T>` class, not an inline `.Validate(...)` lambda; never register `new MyOptions(...)` as a singleton.

Details: `/api/minimal-api/`, `/api/models-and-mapping/`, `/config/options-pattern/`, `/config/dependency-injection/`.

### Terp

- Use Terp before hand-rolling hosting, actor registration, actor lookup or backoff; check `https://terp.noneedconcept.org/llms.txt` before adding a helper.
- Configure the host with one `XxxSetup : ISetup<TTarget>` per concern, listed explicitly via `builder.Setups().Add<T>()` / `app.Setups().Add<T>()`; no registrations dumped in `Program.cs`.
- One actor system per host: a single class deriving from `ActorSystemSetup`; libraries declare actors with `IActorRegistration` (`services.AddActorRegistration<T>()`), applied with `builder.ApplyRegistrations(serviceProvider)` in `BuildSystem`.
- Find actors with `Context.GetActor<TMarker>()`, create them with `ResolveActor<T>()` / `Context.ResolveChildActor<T>(name)`; for per-entity actors use `WithEntityRegion<TKey>` with `IWithEntityId`, not a custom child-per-entity parent.
- Servus and Servus.Akka are retired: never add them to a project.

Details: `/terp/usage/`.
```

## Evolving it

As the project grows, add project-specific context:

* Key actors and their responsibilities
* Domain events and their flow
* External integrations and their contracts
* Decisions the team made and why (ADRs in brief)

The more context `CLAUDE.md` provides, the less the agent has to guess.
