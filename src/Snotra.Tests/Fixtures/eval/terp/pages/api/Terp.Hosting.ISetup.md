---
url: /api/Terp.Hosting.ISetup.md
---
# ISetup

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.ISetup`

Marker for a composable unit of application setup. A setup declares what it configures by implementing [`ISetup`](./Terp.Hosting.ISetup1) once per target (for example `ISetup<IServiceCollection>`); the method is always called `Setup`, overloaded by target. Each implementation hands the setup only the target it names (least privilege). Apply setups with [`BuilderSetupChainExtensions.Setups`](./Terp.Hosting.BuilderSetupChainExtensions) (before build) or [`ApplicationSetupChainExtensions.Setups`](./Terp.Hosting.ApplicationSetupChainExtensions) (after build).

## Remarks

Inside one setup that implements several targets the order is fixed: `IConfigurationManager`, then `ILoggingBuilder`, then `IServiceCollection`, then `IMetricsBuilder`, then the builder type itself (the full-access exception: `ISetup<IHostApplicationBuilder>` runs with every builder, `ISetup<WebApplicationBuilder>` receives the concrete type).
