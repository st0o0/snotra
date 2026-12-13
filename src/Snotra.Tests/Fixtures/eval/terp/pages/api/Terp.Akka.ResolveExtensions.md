---
url: /api/Terp.Akka.ResolveExtensions.md
---
# ResolveExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.ResolveExtensions`

Extensions for creating actors whose dependencies are resolved through `DependencyResolver`.

## Methods

### `ResolveChildActor`

```csharp
ResolveChildActor(IActorContext context, String name, Object[] args)
```

Creates a named child actor of the current actor, resolving its dependencies from DI.

#### Parameters

* `context`: The context of the parent actor.
* `name`: The child's name, or `null` for a generated name.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new child actor.

### `ResolveChildActor`

```csharp
ResolveChildActor(IActorContext context, Object[] args)
```

Creates an unnamed child actor of the current actor, resolving its dependencies from DI.

#### Parameters

* `context`: The context of the parent actor.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new child actor.

### `ResolveChildActor`

```csharp
ResolveChildActor(IActorContext context, String name, Func<Props, Props> configure, Object[] args)
```

Creates a child actor, resolving its dependencies from DI and customizing its `Props` via `configure`.

#### Parameters

* `context`: The context of the parent actor.
* `name`: The child's name, or `null` for a generated name.
* `configure`: Adjusts the props before the actor is created.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new child actor.

### `ResolveChildActor`

```csharp
ResolveChildActor(IActorContext context, Func<Props, Props> configure, Object[] args)
```

Creates an unnamed child actor, resolving its dependencies from DI and customizing its `Props` via `configure`.

#### Parameters

* `context`: The context of the parent actor.
* `configure`: Adjusts the props before the actor is created.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new child actor.

### `ResolveActor`

```csharp
ResolveActor(IActorContext context, String name, Object[] args)
```

Creates a named top-level actor, resolving its dependencies from DI.

#### Parameters

* `context`: The actor context whose system hosts the new actor.
* `name`: The actor's name, or `null` for a generated name.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.

### `ResolveActor`

```csharp
ResolveActor(IActorContext context, Object[] args)
```

Creates an unnamed top-level actor, resolving its dependencies from DI.

#### Parameters

* `context`: The actor context whose system hosts the new actor.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.

### `ResolveActor`

```csharp
ResolveActor(ActorSystem system, Object[] args)
```

Creates an unnamed top-level actor, resolving its dependencies from DI.

#### Parameters

* `system`: The actor system that hosts the new actor.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.

### `ResolveActor`

```csharp
ResolveActor(ActorSystem system, String name, Object[] args)
```

Creates a named top-level actor, resolving its dependencies from DI.

#### Parameters

* `system`: The actor system that hosts the new actor.
* `name`: The actor's name, or `null` for a generated name.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.

### `ResolveActor`

```csharp
ResolveActor(ActorSystem system, String name, Func<Props, Props> configure, Object[] args)
```

Creates a top-level actor, resolving its dependencies from DI and customizing its `Props` via `configure`.

#### Parameters

* `system`: The actor system that hosts the new actor.
* `name`: The actor's name, or `null` for a generated name.
* `configure`: Adjusts the props before the actor is created.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.

### `ResolveActor`

```csharp
ResolveActor(ActorSystem system, Func<Props, Props> configure, Object[] args)
```

Creates an unnamed top-level actor, resolving its dependencies from DI and customizing its `Props` via `configure`.

#### Parameters

* `system`: The actor system that hosts the new actor.
* `configure`: Adjusts the props before the actor is created.
* `args`: Additional constructor arguments that are not resolved from DI.

#### Type parameters

* `TActor`: The actor type.

#### Returns

The new actor.
