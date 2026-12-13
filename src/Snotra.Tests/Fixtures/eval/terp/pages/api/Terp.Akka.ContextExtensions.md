---
url: /api/Terp.Akka.ContextExtensions.md
---
# ContextExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.ContextExtensions`

Extensions for looking up and messaging the children of an `IActorContext`.

## Methods

### `GetChild`

```csharp
GetChild(IActorContext context, String name)
```

Gets the child actor with the given name.

#### Parameters

* `context`: The context of the parent actor.
* `name`: The child's name.

#### Returns

The child, or `Option`None\` if no such child exists.

### `ChildTell`

```csharp
ChildTell(IActorContext context, String name, Object message)
```

Sends `message` to the named child with the parent (`Self`) as sender.

#### Parameters

* `context`: The context of the parent actor.
* `name`: The child's name.
* `message`: The message to send.

#### Returns

`true` if the child exists and the message was sent; otherwise `false`.

### `ChildForward`

```csharp
ChildForward(IActorContext context, String name, Object message)
```

Forwards `message` to the named child, preserving the original sender of the message being processed.

#### Parameters

* `context`: The context of the parent actor.
* `name`: The child's name.
* `message`: The message to forward.

#### Returns

`true` if the child exists and the message was forwarded; otherwise `false`.
