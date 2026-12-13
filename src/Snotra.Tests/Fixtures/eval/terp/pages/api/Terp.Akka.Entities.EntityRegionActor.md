---
url: /api/Terp.Akka.Entities.EntityRegionActor.md
---
# EntityRegionActor

**Namespace:** [`Terp.Akka.Entities`](./Terp.Akka.Entities.Namespace)\
**Full name:** `Terp.Akka.Entities.EntityRegionActor`

A parent actor that routes messages to per-entity child actors by entity identity. Entities are spawned lazily on first message and passivated after being idle.

## Remarks

Uses Akka's own `Passivate` message: an entity requests passivation by sending `Context.Parent.Tell(new Passivate(PoisonPill.Instance))`. The region buffers messages for that entity, sends it the `StopMessage`, and waits for `Terminated`. This is the same protocol as Akka Cluster Sharding, so entity actors work without changes when migrating to `WithShardRegion`.

Uses Akka's own `IMessageExtractor` for message routing, so the same extractor works with both local entity regions and cluster sharding.

Idle entities are passivated automatically after [`EntityRegionOptions.PassivationTimeout`](./Terp.Akka.Entities.EntityRegionOptions).

Entities that terminate unexpectedly (without passivation) more than [`EntityRegionOptions.MaxRestarts`](./Terp.Akka.Entities.EntityRegionOptions) times within [`EntityRegionOptions.RestartWindow`](./Terp.Akka.Entities.EntityRegionOptions) are stopped permanently.

## Constructors

### `EntityRegionActor`

```csharp
EntityRegionActor(Func<IActorContext, String, IActorRef> entityFactory, IMessageExtractor extractor, EntityRegionOptions options, String regionTag, TimeProvider timeProvider)
```

Initializes a new instance of the [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) class.

#### Parameters

* `entityFactory`: Creates a child actor for the given entity identity.
* `extractor`: Extracts entity identity and inner message.
* `options`: Region configuration.
* `regionTag`: Tag value for metrics, typically the registry key type name.
* `timeProvider`: Time source, or `null` for `System`.

#### Exceptions

* `ArgumentNullException`: `entityFactory`, `extractor` or `options` is `null`.

## Properties

### `Timers`

## Methods

### `PreStart`

```csharp
PreStart()
```
