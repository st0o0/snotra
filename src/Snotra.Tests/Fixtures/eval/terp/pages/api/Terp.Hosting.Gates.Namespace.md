---
url: /api/Terp.Hosting.Gates.Namespace.md
---
# Terp.Hosting.Gates Namespace

| Type | Summary |
| --- | --- |
| [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) | A readiness check that must succeed before the host finishes starting, for example "the database accepts connections". Register with `services.AddStartupGate<TGate>()` or `services.AddStartupGate(name, check)`; a ready-made instance is registered with `services.AddSingleton<IStartupGate>(instance)` (together with at least one of the calls above, which installs the evaluating hosted service). Gates are singletons; a scoped service cannot be a gate. See [`StartupGateExtensions`](./Terp.Hosting.Gates.StartupGateExtensions) for the evaluation rules. |
| [`StartupGateExtensions`](./Terp.Hosting.Gates.StartupGateExtensions) | Registers startup gates on an `IServiceCollection` (for a host builder use `builder.Services.AddStartupGate...`). |
| [`StartupGateHostedService`](./Terp.Hosting.Gates.StartupGateHostedService) | Blocks host start in [`StartupGateHostedService.StartingAsync`](./Terp.Hosting.Gates.StartupGateHostedService) until every registered [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) is clear. |
