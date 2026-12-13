---
url: /terp/usage.md
---

# Terp and Terp.Akka

Terp is the foundation library under every Anvil application. If Terp has it, use it. Do not hand-roll hosting, actor registration, actor lookup, backoff or entity regions.

Full reference: [terp.noneedconcept.org](https://terp.noneedconcept.org), machine-readable index at `https://terp.noneedconcept.org/llms.txt`.

## What Terp provides

| Need | Use | Namespace |
|------|-----|-----------|
| Configure one concern of the host | `XxxSetup : ISetup<TTarget>`, chained with `builder.Setups().Add<T>()` and `app.Setups().Add<T>()` | `Terp.Hosting` |
| Block startup until a dependency is ready | `services.AddStartupGate<T>()` or `AddStartupGate(name, check)` | `Terp.Hosting.Gates` |
| The actor system | one class deriving from `ActorSystemSetup` (`ActorSystemName`, `BuildSystem`) | `Terp.Akka.Hosting` |
| A library declares its actors | `IActorRegistration`, registered with `services.AddActorRegistration<T>()`, applied with `builder.ApplyRegistrations(serviceProvider)` in `BuildSystem` | `Terp.Akka.Hosting` |
| Find another actor | `Context.GetActor<TMarker>()`, `TryGetActor`, `GetActorAsync` | `Terp.Akka` |
| Create an actor with DI dependencies | `ResolveActor<T>()`, for children `Context.ResolveChildActor<T>(name)` | `Terp.Akka` |
| Talk to a child by name | `GetChild`, `ChildTell`, `ChildForward` | `Terp.Akka` |
| Restart with backoff | `props.BackoffOnFailure(...)`, `props.BackoffOnStop(...)` | `Terp.Akka` |
| Let a stream continue after a failing element (logged) | `.ResumeOnError(log)` on `Source` or `Flow`, with the actor's `ILoggingAdapter`; use the overload that takes the logger; the one without a logger drops elements silently and is not used in Anvil projects | `Terp.Akka` |
| Retry delays outside actors | `Backoff`, `BackoffPolicy` | `Terp.Resilience` |
| Local per-entity actors with passivation | `WithEntityRegion<TKey>`, `EntityIdExtractor`, messages implement `IWithEntityId` | `Terp.Akka.Entities` |
| Identity on a type | `IWithId` (`Guid Id`), `IWithEntityId` (`string EntityId`) | `Terp`, `Terp.Akka` |
| Time a block or a task | `histogram.StartTimer()`, `TimeAsync`, `TimerScope` | `Terp.Diagnostics` |
| HTTP client metrics | `TerpHttpMetricsHandler` | `Terp.Diagnostics` |
| Collect options validation errors | `ValidationFailures` | `Terp.Options` |
| Async mutual exclusion, free port | `AsyncLock`, `PortFinder` | `Terp.Threading`, `Terp.Network` |

## Rules

### 1. One setup per concern, listed explicitly

Every `Add<T>()` runs when it is called. The order of the calls is the order of the setups. There is no discovery and no ordering attribute.

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Setups()
    .Add<LoggingSetup>()
    .Add<TelemetrySetup>()
    .Add<AkkaSetup>();

var app = builder.Build();
app.Setups().Add<EndpointSetup>();
```

### 2. One actor system per host

Derive once from `ActorSystemSetup`. Libraries never touch the actor system builder directly, they ship an `IActorRegistration`.

```csharp
public sealed class AkkaSetup : ActorSystemSetup
{
    protected override string ActorSystemName => "my-app";

    protected override void BuildSystem(AkkaConfigurationBuilder builder, IServiceProvider serviceProvider) =>
        builder.ApplyRegistrations(serviceProvider);
}
```

### 3. Resolve actors by marker, never pass `IActorRef` through constructors

```csharp
var store = Context.GetActor<IFeedStore>();
```

### 4. Backoff comes from Terp

A backoff supervisor is optional. If you wrap a persistent actor, use `BackoffOnStop`; see [Supervision](../akka/supervision#backoff-for-persistent-actors).

```csharp
var props = resolver.Props<DownloadManager>().BackoffOnStop("download-manager");
```

## Hall of shame

```csharp
// WRONG: registrations spread over Program.cs
builder.Services.AddAkka("my-app", (akka, sp) => { /* 200 lines */ });

// WRONG: hand-rolled retry delay
await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));

// WRONG: actor reference injected through the constructor
public FeedActor(IActorRef store) { }

// WRONG: a custom child-per-entity parent actor
Context.Child(id).GetOrElse(() => Context.ActorOf(props, id));
```

Terp's timers (`StartTimer()`, `TimeAsync`) add an `outcome=success|failure` tag to every measurement. Use them when that tag is wanted; `Stopwatch` plus `histogram.Record(...)` remains fine where a metric should keep its existing tags.

## Before adding a helper

Check the Terp index first. If the helper is generally useful and Terp lacks it, it belongs in Terp, not in a `Core` project of one application.

## Servus

Servus and Servus.Akka are retired. Do not add them to a project. When touching a project that still references them, migrate the touched code to the Terp equivalent.
