---
url: /api/Terp.Hosting.Gates.StartupGateExtensions.md
---
# StartupGateExtensions

**Namespace:** [`Terp.Hosting.Gates`](./Terp.Hosting.Gates.Namespace)\
**Full name:** `Terp.Hosting.Gates.StartupGateExtensions`

Registers startup gates on an `IServiceCollection` (for a host builder use `builder.Services.AddStartupGate...`).

## Remarks

Every [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) registered in the container is evaluated by one internal hosted service in `StartingAsync`. That runs before the `StartAsync` of any hosted service (a web server, an Akka actor system, ...). Relative to other `IHostedLifecycleService` implementations the `StartingAsync` order equals registration order, so the first `AddStartupGate` call decides the position.

All open gates are checked concurrently, then re-checked with exponential backoff (1 second, doubling, capped at 30 seconds) until every gate is clear. Once a gate has returned `true` it is remembered as clear and is not checked again in later rounds, so a flapping gate cannot keep the host from starting. A gate that throws, takes longer than 10 seconds for one check or returns `false` counts as not clear; the names of the open gates are logged. A gate that ignores its `CancellationToken` is abandoned on cancellation.

There is no retry limit of its own: the wait ends when the host start token is cancelled, which includes `HostOptions.StartupTimeout` (30 seconds by default, so raise it for slow dependencies). The resulting `OperationCanceledException` names the gates that were still open. Gates are singletons; scoped services cannot be gates. To register a ready-made instance use `services.AddSingleton<IStartupGate>(instance)` in addition to one of the methods below, which installs the evaluating hosted service.

## Methods

### `AddStartupGate`

```csharp
AddStartupGate(IServiceCollection services)
```

Adds a gate resolved from dependency injection as a singleton, so it may take constructor dependencies. Adding the same `TGate` twice has no further effect.

#### Parameters

* `services`: The service collection.

#### Type parameters

* `TGate`: The gate type.

#### Returns

The service collection, for chaining.

#### Exceptions

* `ArgumentNullException`: `services` is `null`.

### `AddStartupGate`

```csharp
AddStartupGate(IServiceCollection services, String name, Func<CancellationToken, Task<Boolean>> check)
```

Adds a gate implemented by a delegate.

#### Parameters

* `services`: The service collection.
* `name`: The name of the gate, used in logs and exception messages.
* `check`: The check; returns `true` when clear.

#### Returns

The service collection, for chaining.

#### Exceptions

* `ArgumentNullException`: `services` or `check` is `null`.
* `ArgumentException`: `name` is `null`, empty or whitespace.
