---
url: /api/Terp.Hosting.ApplicationSetupChainExtensions.md
---
# ApplicationSetupChainExtensions

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.ApplicationSetupChainExtensions`

Starts a [`SetupChain`](./Terp.Hosting.SetupChain1) on a built application (any `IHost`). The concrete application type is inferred from the receiver; contravariance lets `ISetup<IHost>` serve every application. Reflection-free. For builders see [`BuilderSetupChainExtensions`](./Terp.Hosting.BuilderSetupChainExtensions).

## Example

```csharp
var app = builder.Build();
app.Setups()
    .Add<EndpointsSetup>();
```

## Methods

### `Setups`

```csharp
Setups(T app)
```

Starts a setup chain for a built application.

#### Parameters

* `app`: The built application.

#### Type parameters

* `TApplication`: The concrete application type, inferred from the receiver.

#### Returns

A chain that preserves `TApplication` across all `Add` calls.

#### Exceptions

* `ArgumentNullException`: `app` is `null`.
