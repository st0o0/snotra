---
url: /api/Terp.Hosting.ISetup1.md
---
# ISetup

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.ISetup\`1\`

Setup of one target: the thing the setup may change, for example `IServiceCollection`, `ILoggingBuilder`, `IConfigurationManager`, `IMetricsBuilder`, a builder type (before build) or an application type such as `WebApplication` (after build, applied with `app.Setups().Add(...)`). A class can implement this interface for several targets.

## Type parameters

* `TTarget`: The target. Contravariant, so `ISetup<IHostApplicationBuilder>` also serves every builder type.

## Methods

### `Setup`

```csharp
Setup(T target, SetupContext context)
```

Configures the target.

#### Parameters

* `target`: What the setup may change.
* `context`: Read-only information about the host: configuration and environment.
