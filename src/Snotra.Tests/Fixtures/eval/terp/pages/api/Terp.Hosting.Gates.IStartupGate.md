---
url: /api/Terp.Hosting.Gates.IStartupGate.md
---
# IStartupGate

**Namespace:** [`Terp.Hosting.Gates`](./Terp.Hosting.Gates.Namespace)\
**Full name:** `Terp.Hosting.Gates.IStartupGate`

A readiness check that must succeed before the host finishes starting, for example "the database accepts connections". Register with `services.AddStartupGate<TGate>()` or `services.AddStartupGate(name, check)`; a ready-made instance is registered with `services.AddSingleton<IStartupGate>(instance)` (together with at least one of the calls above, which installs the evaluating hosted service). Gates are singletons; a scoped service cannot be a gate. See [`StartupGateExtensions`](./Terp.Hosting.Gates.StartupGateExtensions) for the evaluation rules.

## Properties

### `Name`

Gets the name used in logs and exception messages to identify this gate. Defaults to the name of the implementing type.

## Methods

### `CheckAsync`

```csharp
CheckAsync(CancellationToken cancellationToken)
```

Checks whether the gate is clear. Implementations should honour `cancellationToken` and must not block synchronously; a gate that ignores the token is still abandoned when startup is cancelled.

#### Parameters

* `cancellationToken`: Cancelled when the host start is aborted or when the per-check timeout of 10 seconds elapses.

#### Returns

`true` when the gate is clear; `false` to be checked again later.
