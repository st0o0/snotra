---
url: /api.md
---
# API Reference

Generated from the XML documentation of the Terp packages.

## [Terp](./Terp.Namespace)

| Type | Summary |
| --- | --- |
| [`DateTimeExtensions`](./Terp.DateTimeExtensions) | Predicate helpers on `DateTime`. |
| [`IWithId`](./Terp.IWithId) | A type with a unique `Guid` identity. |

## [Terp.Akka](./Terp.Akka.Namespace)

| Type | Summary |
| --- | --- |
| [`AkkaOptionsExtensions`](./Terp.Akka.AkkaOptionsExtensions) | Pattern-matching helpers for `Option`, which has no `Match` of its own. |
| [`BackoffExtensions`](./Terp.Akka.BackoffExtensions) | Extensions for wrapping `Props` in a `BackoffSupervisor`. |
| [`ContextExtensions`](./Terp.Akka.ContextExtensions) | Extensions for looking up and messaging the children of an `IActorContext`. |
| [`IWithEntityId`](./Terp.Akka.IWithEntityId) | Implemented by messages or types that carry an entity identity, e.g. for a sharding message extractor or routing. |
| [`RegistryExtensions`](./Terp.Akka.RegistryExtensions) | Extensions for looking up actors in the Akka.Hosting `ActorRegistry` of an `ActorSystem`. |
| [`ResolveExtensions`](./Terp.Akka.ResolveExtensions) | Extensions for creating actors whose dependencies are resolved through `DependencyResolver`. |
| [`StreamSupervisionExtensions`](./Terp.Akka.StreamSupervisionExtensions) | Extensions for applying a resuming supervision strategy to `Source` and `Flow` stages. |

## [Terp.Akka.Entities](./Terp.Akka.Entities.Namespace)

| Type | Summary |
| --- | --- |
| [`EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor) | Default `IMessageExtractor` that casts messages to [`IWithEntityId`](./Terp.Akka.IWithEntityId). Messages that do not implement [`IWithEntityId`](./Terp.Akka.IWithEntityId) return `null` for the entity identity. The shard count defaults to 100; adjust via [`EntityIdExtractor.EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor). |
| [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) | A parent actor that routes messages to per-entity child actors by entity identity. Entities are spawned lazily on first message and passivated after being idle. |
| [`EntityRegionExtensions`](./Terp.Akka.Entities.EntityRegionExtensions) | Extension methods for registering an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) with Akka.Hosting. |
| [`EntityRegionOptions`](./Terp.Akka.Entities.EntityRegionOptions) | Configuration for an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor): passivation, restart limits and entity caps. |

## [Terp.Akka.Hosting](./Terp.Akka.Hosting.Namespace)

| Type | Summary |
| --- | --- |
| [`ActorRegistrationExtensions`](./Terp.Akka.Hosting.ActorRegistrationExtensions) | Extension methods for registering and applying [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) instances. |
| [`ActorSystemSetup`](./Terp.Akka.Hosting.ActorSystemSetup) | Base class for the setup that owns the one `ActorSystem` of a host: it registers it via Akka.Hosting under [`ActorSystemSetup.ActorSystemName`](./Terp.Akka.Hosting.ActorSystemSetup) and configures it in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup). Only one actor system can be registered per service collection. |
| [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) | Allows a library to declare its actor topology without the host knowing the actor types directly. Register implementations via [`ActorRegistrationExtensions.AddActorRegistration`](./Terp.Akka.Hosting.ActorRegistrationExtensions) and dispatch them in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup) with [`ActorRegistrationExtensions.ApplyRegistrations`](./Terp.Akka.Hosting.ActorRegistrationExtensions). |

## [Terp.Diagnostics](./Terp.Diagnostics.Namespace)

| Type | Summary |
| --- | --- |
| [`CounterExtensions`](./Terp.Diagnostics.CounterExtensions) | Semantic increment/decrement helpers for `Counter` and `UpDownCounter`. |
| [`HistogramTimerExtensions`](./Terp.Diagnostics.HistogramTimerExtensions) | Extensions to time code blocks into a `Histogram` of seconds. |
| [`TerpHttpMetricsHandler`](./Terp.Diagnostics.TerpHttpMetricsHandler) | Adds the tags `api=<apiName>` and `status_class` (`2xx`, `3xx`, …, or `error`) to the built-in HttpClient metrics (meter `System.Net.Http`, e.g. `http.client.request.duration`) of every request that passes through it. It records no instruments of its own. |
| [`TimerScope`](./Terp.Diagnostics.TimerScope) | Measures the time between [`HistogramTimerExtensions.StartTimer`](./Terp.Diagnostics.HistogramTimerExtensions) and [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope) and records it in seconds on a `Histogram`. Allocation-free. |

## [Terp.Hosting](./Terp.Hosting.Namespace)

| Type | Summary |
| --- | --- |
| [`ApplicationSetupChainExtensions`](./Terp.Hosting.ApplicationSetupChainExtensions) | Starts a [`SetupChain`](./Terp.Hosting.SetupChain1) on a built application (any `IHost`). The concrete application type is inferred from the receiver; contravariance lets `ISetup<IHost>` serve every application. Reflection-free. For builders see [`BuilderSetupChainExtensions`](./Terp.Hosting.BuilderSetupChainExtensions). |
| [`BuilderSetupChainExtensions`](./Terp.Hosting.BuilderSetupChainExtensions) | Starts a [`SetupChain`](./Terp.Hosting.SetupChain1) on a builder before build. The concrete builder type is inferred from the receiver and preserved across the chain, so `builder.Setups().Add<X>().Add<Y>()` keeps the type (e.g. `WebApplicationBuilder`) without requiring the consumer to spell it out. For built applications see [`ApplicationSetupChainExtensions`](./Terp.Hosting.ApplicationSetupChainExtensions). |
| [`ISetup`](./Terp.Hosting.ISetup) | Marker for a composable unit of application setup. A setup declares what it configures by implementing [`ISetup`](./Terp.Hosting.ISetup1) once per target (for example `ISetup<IServiceCollection>`); the method is always called `Setup`, overloaded by target. Each implementation hands the setup only the target it names (least privilege). Apply setups with [`BuilderSetupChainExtensions.Setups`](./Terp.Hosting.BuilderSetupChainExtensions) (before build) or [`ApplicationSetupChainExtensions.Setups`](./Terp.Hosting.ApplicationSetupChainExtensions) (after build). |
| [`ISetup`](./Terp.Hosting.ISetup1) | Setup of one target: the thing the setup may change, for example `IServiceCollection`, `ILoggingBuilder`, `IConfigurationManager`, `IMetricsBuilder`, a builder type (before build) or an application type such as `WebApplication` (after build, applied with `app.Setups().Add(...)`). A class can implement this interface for several targets. |
| [`SetupChain`](./Terp.Hosting.SetupChain1) | A fluent chain that applies [`ISetup`](./Terp.Hosting.ISetup) instances to a target while preserving the concrete target type. Each [`SetupChain.Add`](./Terp.Hosting.SetupChain1) or [`SetupChain.Add`](./Terp.Hosting.SetupChain1) call applies the setup immediately; there is no deferred execution. Obtain a chain with [`BuilderSetupChainExtensions.Setups`](./Terp.Hosting.BuilderSetupChainExtensions) (builder) or [`ApplicationSetupChainExtensions.Setups`](./Terp.Hosting.ApplicationSetupChainExtensions) (application). |
| [`SetupContext`](./Terp.Hosting.SetupContext) | Read-only information handed to a setup next to its target: the target is what it may change, the context is only readable. |

## [Terp.Hosting.Gates](./Terp.Hosting.Gates.Namespace)

| Type | Summary |
| --- | --- |
| [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) | A readiness check that must succeed before the host finishes starting, for example "the database accepts connections". Register with `services.AddStartupGate<TGate>()` or `services.AddStartupGate(name, check)`; a ready-made instance is registered with `services.AddSingleton<IStartupGate>(instance)` (together with at least one of the calls above, which installs the evaluating hosted service). Gates are singletons; a scoped service cannot be a gate. See [`StartupGateExtensions`](./Terp.Hosting.Gates.StartupGateExtensions) for the evaluation rules. |
| [`StartupGateExtensions`](./Terp.Hosting.Gates.StartupGateExtensions) | Registers startup gates on an `IServiceCollection` (for a host builder use `builder.Services.AddStartupGate...`). |
| [`StartupGateHostedService`](./Terp.Hosting.Gates.StartupGateHostedService) | Blocks host start in [`StartupGateHostedService.StartingAsync`](./Terp.Hosting.Gates.StartupGateHostedService) until every registered [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) is clear. |

## [Terp.Network](./Terp.Network.Namespace)

| Type | Summary |
| --- | --- |
| [`PortFinder`](./Terp.Network.PortFinder) | Helpers for finding free local TCP ports. |

## [Terp.Options](./Terp.Options.Namespace)

| Type | Summary |
| --- | --- |
| [`ValidationFailures`](./Terp.Options.ValidationFailures) | Collects validation failures for an options validator and maps them to a `ValidateOptionsResult`. |

## [Terp.Resilience](./Terp.Resilience.Namespace)

| Type | Summary |
| --- | --- |
| [`Backoff`](./Terp.Resilience.Backoff) | Factory for exponential [`BackoffPolicy`](./Terp.Resilience.BackoffPolicy) instances. |
| [`BackoffPolicy`](./Terp.Resilience.BackoffPolicy) | Calculates exponential backoff delays. Immutable; thread-safe when its random source is. |

## [Terp.Threading](./Terp.Threading.Namespace)

| Type | Summary |
| --- | --- |
| [`AsyncLock`](./Terp.Threading.AsyncLock) | Provides asynchronous mutual exclusion via a scoped lock. Only one caller holds the lock at a time. |
| [`AsyncLockScope`](./Terp.Threading.AsyncLockScope) | The scope returned by [`AsyncLock.AcquireAsync`](./Terp.Threading.AsyncLock). Disposing it releases the lock. |
