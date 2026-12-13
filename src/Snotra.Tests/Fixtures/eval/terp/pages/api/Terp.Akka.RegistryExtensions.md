---
url: /api/Terp.Akka.RegistryExtensions.md
---
# RegistryExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.RegistryExtensions`

Extensions for looking up actors in the Akka.Hosting `ActorRegistry` of an `ActorSystem`.

## Methods

### `GetActor`

```csharp
GetActor(IActorContext context)
```

Gets the actor registered under `T` in the actor registry.

#### Parameters

* `context`: The actor context whose system registry is used.

#### Type parameters

* `T`: The registry key type.

#### Exceptions

* `MissingActorRegistryEntryException`: No actor is registered for `T`.

### `GetActor`

```csharp
GetActor(ActorSystem system)
```

Gets the actor registered under `T` in the actor registry.

#### Parameters

* `system`: The actor system whose registry is used.

#### Type parameters

* `T`: The registry key type.

#### Exceptions

* `MissingActorRegistryEntryException`: No actor is registered for `T`.

### `TryGetActor`

```csharp
TryGetActor(IActorContext context, IActorRef actor)
```

Tries to get the actor registered under `T` in the actor registry.

#### Parameters

* `context`: The actor context whose system registry is used.
* `actor`: The registered actor, or `Nobody` if none is registered.

#### Type parameters

* `T`: The registry key type.

#### Returns

`true` if an actor is registered for `T`; otherwise `false`.

### `TryGetActor`

```csharp
TryGetActor(ActorSystem system, IActorRef actor)
```

Tries to get the actor registered under `T` in the actor registry.

#### Parameters

* `system`: The actor system whose registry is used.
* `actor`: The registered actor, or `Nobody` if none is registered.

#### Type parameters

* `T`: The registry key type.

#### Returns

`true` if an actor is registered for `T`; otherwise `false`.

### `TryGetActor`

```csharp
TryGetActor(IActorContext context, Type key, IActorRef actor)
```

Tries to get the actor registered under `key` in the actor registry.

#### Parameters

* `context`: The actor context whose system registry is used.
* `key`: The registry key type.
* `actor`: The registered actor, or `Nobody` if none is registered.

#### Returns

`true` if an actor is registered for `key`; otherwise `false`.

### `TryGetActor`

```csharp
TryGetActor(ActorSystem system, Type key, IActorRef actor)
```

Tries to get the actor registered under `key` in the actor registry.

#### Parameters

* `system`: The actor system whose registry is used.
* `key`: The registry key type.
* `actor`: The registered actor, or `Nobody` if none is registered.

#### Returns

`true` if an actor is registered for `key`; otherwise `false`.

### `GetActorAsync`

```csharp
GetActorAsync(IActorContext context)
```

Gets the actor registered under `T`, waiting until it is registered if necessary.

#### Parameters

* `context`: The actor context whose system registry is used.

#### Type parameters

* `T`: The registry key type.

#### Returns

A task that completes with the actor as soon as it is registered; it does not throw for missing entries.

### `GetActorAsync`

```csharp
GetActorAsync(ActorSystem system)
```

Gets the actor registered under `T`, waiting until it is registered if necessary.

#### Parameters

* `system`: The actor system whose registry is used.

#### Type parameters

* `T`: The registry key type.

#### Returns

A task that completes with the actor as soon as it is registered; it does not throw for missing entries.

### `GetRegistry`

```csharp
GetRegistry(ActorSystem system)
```

Gets the read-only actor registry of the actor system.

#### Parameters

* `system`: The actor system.

#### Returns

The `ActorRegistry` extension of `system`, exposed read-only.
