---
url: /api/Terp.Threading.AsyncLock.md
---
# AsyncLock

**Namespace:** [`Terp.Threading`](./Terp.Threading.Namespace)\
**Full name:** `Terp.Threading.AsyncLock`

Provides asynchronous mutual exclusion via a scoped lock. Only one caller holds the lock at a time.

## Remarks

The lock is not reentrant: acquiring the same [`AsyncLock`](./Terp.Threading.AsyncLock) twice on the same async call chain will deadlock, the same as `SemaphoreSlim` with a count of one.

## Methods

### `AcquireAsync`

```csharp
AcquireAsync(CancellationToken cancellationToken)
```

Acquires the lock. The returned [`AsyncLockScope`](./Terp.Threading.AsyncLockScope) releases it on disposal.

#### Parameters

* `cancellationToken`: Token to cancel the wait.

#### Returns

A scope that releases the lock when disposed.

#### Exceptions

* `OperationCanceledException`: `cancellationToken` was cancelled.
* `ObjectDisposedException`: This instance has been disposed.

### `Dispose`

```csharp
Dispose()
```
