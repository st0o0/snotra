---
url: /api/Terp.Resilience.BackoffPolicy.md
---
# BackoffPolicy

**Namespace:** [`Terp.Resilience`](./Terp.Resilience.Namespace)\
**Full name:** `Terp.Resilience.BackoffPolicy`

Calculates exponential backoff delays. Immutable; thread-safe when its random source is.

## Methods

### `Delay`

```csharp
Delay(Int32 attempt)
```

Returns the delay for the given attempt, capped at the maximum delay. Does not overflow for large attempts.

#### Parameters

* `attempt`: The zero-based attempt number.

#### Exceptions

* `ArgumentOutOfRangeException`: `attempt` is negative.

### `DelayWithJitter`

```csharp
DelayWithJitter(Int32 attempt)
```

Returns [`BackoffPolicy.Delay`](./Terp.Resilience.BackoffPolicy) scaled by a random factor in \[0.75, 1.25), never exceeding the maximum delay.

#### Parameters

* `attempt`: The zero-based attempt number.

#### Exceptions

* `ArgumentOutOfRangeException`: `attempt` is negative.
