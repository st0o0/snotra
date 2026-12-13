---
url: /api/Terp.Akka.Entities.Namespace.md
---
# Terp.Akka.Entities Namespace

| Type | Summary |
| --- | --- |
| [`EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor) | Default `IMessageExtractor` that casts messages to [`IWithEntityId`](./Terp.Akka.IWithEntityId). Messages that do not implement [`IWithEntityId`](./Terp.Akka.IWithEntityId) return `null` for the entity identity. The shard count defaults to 100; adjust via [`EntityIdExtractor.EntityIdExtractor`](./Terp.Akka.Entities.EntityIdExtractor). |
| [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) | A parent actor that routes messages to per-entity child actors by entity identity. Entities are spawned lazily on first message and passivated after being idle. |
| [`EntityRegionExtensions`](./Terp.Akka.Entities.EntityRegionExtensions) | Extension methods for registering an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) with Akka.Hosting. |
| [`EntityRegionOptions`](./Terp.Akka.Entities.EntityRegionOptions) | Configuration for an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor): passivation, restart limits and entity caps. |
