---
url: /api/Terp.Akka.Entities.EntityRegionExtensions.md
---
# EntityRegionExtensions

**Namespace:** [`Terp.Akka.Entities`](./Terp.Akka.Entities.Namespace)\
**Full name:** `Terp.Akka.Entities.EntityRegionExtensions`

Extension methods for registering an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) with Akka.Hosting.

## Methods

### `WithEntityRegion`

```csharp
WithEntityRegion(AkkaConfigurationBuilder builder, Func<IDependencyResolver, Props> entityPropsFactory, Action<EntityRegionOptions> configure, IMessageExtractor extractor)
```

Registers an [`EntityRegionActor`](./Terp.Akka.Entities.EntityRegionActor) in the actor registry under `TKey`.

#### Parameters

* `builder`: The Akka configuration builder.
* `entityPropsFactory`: Creates the `Props` for an entity actor given the dependency resolver.
* `configure`: Optional; configures the [`EntityRegionOptions`](./Terp.Akka.Entities.EntityRegionOptions).
* `extractor`: Optional; the message extractor. Defaults to [`EntityIdExtractor.Instance`](./Terp.Akka.Entities.EntityIdExtractor).

#### Type parameters

* `TKey`: The registry key type, used with `GetActor<TKey>()` to resolve the region.

#### Returns

The builder, for chaining.

#### Exceptions

* `ArgumentNullException`: `builder` or `entityPropsFactory` is `null`.
