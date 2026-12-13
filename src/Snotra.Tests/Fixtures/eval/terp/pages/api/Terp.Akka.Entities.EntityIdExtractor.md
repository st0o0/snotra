---
url: /api/Terp.Akka.Entities.EntityIdExtractor.md
---
# EntityIdExtractor

**Namespace:** [`Terp.Akka.Entities`](./Terp.Akka.Entities.Namespace)\
**Full name:** `Terp.Akka.Entities.EntityIdExtractor`

Default `IMessageExtractor` that casts messages to [`IWithEntityId`](./Terp.Akka.IWithEntityId). Messages that do not implement [`IWithEntityId`](./Terp.Akka.IWithEntityId) return `null` for the entity identity. The shard count defaults to 100; adjust via [`EntityIdExtractor.EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor).

## Remarks

This extractor is compatible with both [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) (local) and `WithShardRegion` (cluster), so switching between the two requires no extractor changes.

## Constructors

### `EntityIdExtractor`

```csharp
EntityIdExtractor(Int32 maxNumberOfShards)
```

Initializes a new instance of the [`EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor) class.

#### Parameters

* `maxNumberOfShards`: The maximum number of shards (only relevant when used with cluster sharding).

## Properties

### `Instance`

A shared instance with 100 shards (shard count is only relevant for cluster sharding).

## Methods

### `EntityId`

```csharp
EntityId(Object)
```
