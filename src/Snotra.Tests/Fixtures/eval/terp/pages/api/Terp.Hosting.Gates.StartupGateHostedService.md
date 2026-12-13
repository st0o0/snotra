---
url: /api/Terp.Hosting.Gates.StartupGateHostedService.md
---
# StartupGateHostedService

**Namespace:** [`Terp.Hosting.Gates`](./Terp.Hosting.Gates.Namespace)\
**Full name:** `Terp.Hosting.Gates.StartupGateHostedService`

Blocks host start in [`StartupGateHostedService.StartingAsync`](./Terp.Hosting.Gates.StartupGateHostedService) until every registered [`IStartupGate`](./Terp.Hosting.Gates.IStartupGate) is clear.

## Constructors

### `StartupGateHostedService`

```csharp
StartupGateHostedService(IEnumerable<IStartupGate>, ILogger, Func<TimeSpan, CancellationToken, Task>, TimeSpan)
```

Test seam: the wait between rounds and the per-check timeout can be replaced.
