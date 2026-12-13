---
url: /akka/persistence.md
---

# Persistence Conventions

Three tools, each with exactly one job.

| Tool | Job |
|------|-----|
| `Persist(evt, callback)` | Write the event to the journal. Stashes incoming commands until the callback runs. State update goes in the callback. |
| `DeferAsync(evt, callback)` | Run the callback **after all preceding `Persist`/`PersistAsync` handlers of the actor have run**. Persists nothing; `evt` is not journaled or replayed, and the callback is not invoked if the actor restarts or stops before the journal has confirmed the preceding writes. |
| `SaveSnapshot(state)` | Compact recovery for unbounded-growth actors. Interval-based. |

## Persist

```csharp
private void HandlePause(PauseDownload cmd)
{
    var evt = new PersistedPaused(cmd.Id, At: _time.GetUtcNow());
    Persist(evt, e =>
    {
        _state.Apply(e);
        Sender.Tell(new PauseDownloadCompleted());   // inline: single reply
    });
}
```

`Sender` is preserved inside `Persist` callbacks, so no `var sender = Sender` capture is needed (unlike `PersistAsync`).

## DeferAsync

Use when a side effect has no event of its own and must run after the `Persist`/`PersistAsync` handlers that were issued before it, and is non-trivial:

* starting external processes or HTTP calls
* fan-out to two or more actors
* sending a response after nested Persists

Call `DeferAsync` after the `Persist` calls in the command handler, as below. `Sender` is the original sender of the command inside the callback.

```csharp
private const int SnapshotInterval = 10;

private void HandleCreate(CreateDownload cmd)
{
    Persist(new PersistedCreated(cmd.Id), e =>
    {
        _state.Apply(e);
        if (LastSequenceNr % SnapshotInterval == 0)
            SaveSnapshot(_state.GetPersistenceState());
    });
    DeferAsync("notify", _ =>
    {
        _manager.Tell(_state.GetRegistryUpdate());
        Sender.Tell(new CreateDownloadCompleted(_state.Id));
    });
}
```

::: warning CRITICAL: never call Persist inside a DeferAsync callback
Do **not** put a call to `DispatchNext` or any other method that calls `Persist`/`PersistAll`
inside a `DeferAsync` callback, i.e. never wrap a handler that persists in `DeferAsync`.
Verified against Akka.NET 1.5.75: the inner events are written to the journal, but

* commands are not stashed for that `Persist`, so other commands run between the call and its handler, and
* after the inner handler has run, the actor processes one more command and then stashes every later one forever.

Keep persisting calls inline in the outer `Persist` callback (nested `Persist` works and keeps stashing).
Because a deferred callback is not journaled, do not rely on it for anything that must
survive a crash or restart: it is neither replayed on recovery nor run if the actor
dies before the journal confirms the preceding writes.
:::

Inline in the Persist callback is fine for a single `Sender.Tell`, logging, and metrics counters.

## Snapshots

* Only for unbounded-growth actors (singletons, long-lived entities). Short-lived entities with a handful of events need none.
* Interval-based: `LastSequenceNr % SnapshotInterval == 0`.
* Always snapshot the persistence DTO: `SaveSnapshot(_state.GetPersistenceState())`, never `SaveSnapshot(_state)`.

::: warning Never snapshot unconditionally
`SaveSnapshot` in every Persist callback doubles I/O per command.
:::

## PersistenceId

Singletons use a literal. Entities use a prefix plus the entity ID via the C# 14 `field` keyword: the getter adds the prefix, the constructor assigns the raw ID.

```csharp
// Singleton
public override string PersistenceId => "feed-crawl";

// Entity
public override string PersistenceId { get => $"download-{field}"; }
// constructor:
public DownloadWorker(string entityId) { PersistenceId = entityId; }
```

## Persistence DTOs

Live in a dedicated persistence project, separate from message types.

* **Extend-only records.** Add members; never remove or change existing ones.
* **No `Event`/`Dto` suffix:** `PersistedPaused`, `PersistedDownloadState`.
* **Explicit `int` values on every enum**, starting at 0. Never change, reuse or reorder.
* No serialization attributes on shared enums, no custom serializers.

```csharp
public enum PersistedSearchSource
{
    Unknown = 0,
    Api = 1,
    Manual = 2,
    Feed = 4      // gaps are fine; 3 stays retired
}
```

### Concrete collections only

Persistence DTOs use `List<T>` or `T[]` for collections, never interfaces or immutable types.

| Allowed | Forbidden |
|---------|-----------|
| `List<T>`, `T[]` | `IReadOnlyList<T>`, `IReadOnlyCollection<T>` |
| `Dictionary<TKey, TValue>` | `ImmutableList<T>`, `ImmutableArray<T>` |
| Primitives, nullable primitives, other `Persisted*` records | `ReadOnlyCollection<T>` |

Newtonsoft.Json requires a public constructor to deserialize a collection. Interface and immutable types may resolve at runtime to internal wrappers (e.g. `<>z__ReadOnlyList<T>` from `ImmutableArray.AsReadOnlyList()`) that have no public constructor, causing `Unable to find a constructor` errors on actor recovery.

The DTO is a serialization contract shaped for the serializer. Immutability belongs in the domain state, not in the wire format.

```csharp
// Good: concrete collection
public sealed record PersistedPlaylist(string Id, List<string> TrackIds);

// Bad: interface that may deserialize as an internal wrapper
public sealed record PersistedPlaylist(string Id, IReadOnlyList<string> TrackIds);
```

## Mapping

Conversion between domain messages and persistence DTOs lives in the **domain project** as `*MappingExtensions.cs`. The shared core references both sides but contains no mapping logic.

```csharp
public static class DownloadMappingExtensions
{
    public static PersistedDownloadStatus ToPersistence(this DownloadStatus s) => s switch
    {
        DownloadStatus.Queued => PersistedDownloadStatus.Queued,
        DownloadStatus.Done   => PersistedDownloadStatus.Done,
        _ => throw new ArgumentOutOfRangeException(nameof(s), s, null)
    };
}
```

Enum conversion uses exhaustive `switch` expressions, never numeric casts.
