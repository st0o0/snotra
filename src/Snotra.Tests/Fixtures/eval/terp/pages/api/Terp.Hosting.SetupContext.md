---
url: /api/Terp.Hosting.SetupContext.md
---
# SetupContext

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.SetupContext`

Read-only information handed to a setup next to its target: the target is what it may change, the context is only readable.

## Constructors

### `SetupContext`

```csharp
SetupContext(IConfiguration configuration, IHostEnvironment environment)
```

Initializes a new instance of the [`SetupContext`](./Terp.Hosting.SetupContext) class.

#### Parameters

* `configuration`: The application configuration.
* `environment`: The host environment.

#### Exceptions

* `ArgumentNullException`: `configuration` or `environment` is `null`.

## Properties

### `Configuration`

Gets the application configuration.

### `Environment`

Gets the host environment.
