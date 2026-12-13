---
url: /api/Terp.Hosting.BuilderSetupChainExtensions.md
---
# BuilderSetupChainExtensions

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.BuilderSetupChainExtensions`

Starts a [`SetupChain`](./Terp.Hosting.SetupChain1) on a builder before build. The concrete builder type is inferred from the receiver and preserved across the chain, so `builder.Setups().Add<X>().Add<Y>()` keeps the type (e.g. `WebApplicationBuilder`) without requiring the consumer to spell it out. For built applications see [`ApplicationSetupChainExtensions`](./Terp.Hosting.ApplicationSetupChainExtensions).

## Example

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Setups()
    .Add<ConfigSetup>()
    .Add<AkkaSetup>();
var app = builder.Build();   // still WebApplication
```

## Remarks

Each [`SetupChain.Add`](./Terp.Hosting.SetupChain1) dispatches the setup to the builder's sub-targets in the fixed order: `IConfigurationManager`, `ILoggingBuilder`, `IServiceCollection`, `IMetricsBuilder`, then the builder type itself. The dispatch is pure pattern matching: reflection-free and trim/AOT-safe.

## Methods

### `Setups`

```csharp
Setups(T builder)
```

Starts a setup chain for a builder.

#### Parameters

* `builder`: The builder.

#### Type parameters

* `TBuilder`: The concrete builder type, inferred from the receiver.

#### Returns

A chain that preserves `TBuilder` across all `Add` calls.

#### Exceptions

* `ArgumentNullException`: `builder` is `null`.
