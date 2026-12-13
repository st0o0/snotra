---
url: /api/Terp.Akka.Entities.EntityRegionOptions.md
---
# EntityRegionOptions

**Namespace:** [`Terp.Akka.Entities`](./Terp.Akka.Entities.Namespace)\
**Full name:** `Terp.Akka.Entities.EntityRegionOptions`

Configuration for an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor): passivation, restart limits and entity caps.

## Properties

### `PassivationTimeout`

How long an entity may be idle before passivation. Default 2 minutes.

### `PassivationInterval`

How often the region checks for idle entities. Default 1 minute.

### `MaxRestarts`

Maximum unexpected terminations within [`EntityRegionOptions.RestartWindow`](./Terp.Akka.Entities.EntityRegionOptions) before an entity is stopped permanently. Default 3.

### `RestartWindow`

The sliding window in which [`EntityRegionOptions.MaxRestarts`](./Terp.Akka.Entities.EntityRegionOptions) is counted. Default 1 minute.

### `MaxEntities`

Maximum number of live entities. 0 means unlimited. Default 0.

### `MaxBufferedMessagesPerEntity`

Maximum messages buffered per entity during passivation. Overflow goes to `DeadLetters`. Default 1000.
