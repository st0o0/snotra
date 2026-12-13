---
url: /api/Terp.Akka.BackoffExtensions.md
---
# BackoffExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.BackoffExtensions`

Extensions for wrapping `Props` in a `BackoffSupervisor`.

## Methods

### `BackoffOnFailure`

```csharp
BackoffOnFailure(Props childProps, String childName, Nullable<TimeSpan> minBackoff, Nullable<TimeSpan> maxBackoff, Double randomFactor, Func<BackoffOptions, BackoffOptions> configure)
```

Wraps the child in a backoff supervisor that restarts it with exponential backoff when it fails. Defaults to 3s minimum, 30s maximum, a random factor of 0.2 and unlimited retries.

#### Parameters

* `childProps`: The props of the supervised child.
* `childName`: The name of the supervised child.
* `minBackoff`: The minimum backoff, or `null` for 3 seconds.
* `maxBackoff`: The maximum backoff, or `null` for 30 seconds.
* `randomFactor`: The random jitter added to the backoff, as a fraction.
* `configure`: Optional; adjusts the `BackoffOptions` before the supervisor props are created.

#### Returns

The props of the backoff supervisor.

### `BackoffOnStop`

```csharp
BackoffOnStop(Props childProps, String childName, Nullable<TimeSpan> minBackoff, Nullable<TimeSpan> maxBackoff, Double randomFactor, Func<BackoffOptions, BackoffOptions> configure)
```

Wraps the child in a backoff supervisor that restarts it with exponential backoff when it stops. Defaults to 3s minimum, 30s maximum, a random factor of 0.2 and unlimited retries.

#### Parameters

* `childProps`: The props of the supervised child.
* `childName`: The name of the supervised child.
* `minBackoff`: The minimum backoff, or `null` for 3 seconds.
* `maxBackoff`: The maximum backoff, or `null` for 30 seconds.
* `randomFactor`: The random jitter added to the backoff, as a fraction.
* `configure`: Optional; adjusts the `BackoffOptions` before the supervisor props are created.

#### Returns

The props of the backoff supervisor.
