---
url: /api/Terp.Diagnostics.TimerScope.md
---
# TimerScope

**Namespace:** [`Terp.Diagnostics`](./Terp.Diagnostics.Namespace)\
**Full name:** `Terp.Diagnostics.TimerScope`

Measures the time between [`HistogramTimerExtensions.StartTimer`](./Terp.Diagnostics.HistogramTimerExtensions) and [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope) and records it in seconds on a `Histogram`. Allocation-free.

## Example

```csharp
using var timer = histogram.StartTimer(new("api", "tmdb"));
try { await CallAsync(); }
catch { timer.Fail(); throw; }
```

## Remarks

Every measurement carries the tag `outcome` with the value `success`, or `failure` after [`TimerScope.Fail`](./Terp.Diagnostics.TimerScope) was called. The tag is always present so dashboards can group and filter on it without handling a missing label.

This is a mutable struct (a `readonly struct` cannot carry the outcome without a heap allocation). Use it directly in a `using` statement or declaration, where the compiler passes the variable by reference. Do not copy it: [`TimerScope.Fail`](./Terp.Diagnostics.TimerScope) and [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope) act on the copy they are called on, so a copied scope that is disposed twice records twice. Do not box it either. Disposing the same variable more than once is a no-op.

## Methods

### `Fail`

```csharp
Fail()
```

Marks the measurement as failed; [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope) then records `outcome=failure`. Has no effect after disposal.

### `Dispose`

```csharp
Dispose()
```

Records the elapsed seconds once. Further calls and calls on a default instance do nothing.
