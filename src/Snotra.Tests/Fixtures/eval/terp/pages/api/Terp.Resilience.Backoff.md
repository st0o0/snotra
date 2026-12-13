---
url: /api/Terp.Resilience.Backoff.md
---
# Backoff

**Namespace:** [`Terp.Resilience`](./Terp.Resilience.Namespace)\
**Full name:** `Terp.Resilience.Backoff`

Factory for exponential [`BackoffPolicy`](./Terp.Resilience.BackoffPolicy) instances.

## Methods

### `Create`

```csharp
Create(TimeSpan initialDelay, Double multiplier, Nullable<TimeSpan> maxDelay, Random random)
```

Creates an exponential backoff policy: `initialDelay * multiplier^attempt`, capped at `maxDelay`.

#### Parameters

* `initialDelay`: The delay for attempt 0.
* `multiplier`: The growth factor per attempt; must be at least 1.
* `maxDelay`: The upper bound for any delay, or `null` for `MaxValue`.
* `random`: The random source for [`BackoffPolicy.DelayWithJitter`](./Terp.Resilience.BackoffPolicy), or `null` for `Shared`.

#### Exceptions

* `ArgumentOutOfRangeException`: `multiplier` is less than 1.
