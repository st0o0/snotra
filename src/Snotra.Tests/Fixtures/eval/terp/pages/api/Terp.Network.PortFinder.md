---
url: /api/Terp.Network.PortFinder.md
---
# PortFinder

**Namespace:** [`Terp.Network`](./Terp.Network.Namespace)\
**Full name:** `Terp.Network.PortFinder`

Helpers for finding free local TCP ports.

## Methods

### `FindFreeLocalPort`

```csharp
FindFreeLocalPort()
```

Returns an unused local TCP port on the current host (IPv4).

#### Returns

The port number.

#### Exceptions

* `SocketException`: No socket could be bound.
