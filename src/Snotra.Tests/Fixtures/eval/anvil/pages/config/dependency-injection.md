---
url: /config/dependency-injection.md
---

# DI Conventions

Dependency injection is organized per domain and composed in `Program.cs`. The container is never queried by application code.

## Composable `Add*` extensions

Group related registrations into `Add*` extension methods on `IServiceCollection`. Tests can then reuse the same composition.

```csharp
public static class SearchServiceCollectionExtensions
{
    public static IServiceCollection AddSearch(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SearchOptions>()
            .Bind(configuration.GetSection(SearchOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<SearchOptions>, SearchOptionsValidator>();

        services.AddHttpClient<IMediaClient, MediaClient>();
        return services;
    }
}
```

## Per-domain setups

Each domain owns a setup, a class named `XxxSetup` that implements `ISetup<TTarget>` (for example `ISetup<IServiceCollection>`, see [Terp](../terp/usage)). The host applies them in a deliberate order.

```csharp
builder.Setups()
    .Add<LoggingSetup>()
    .Add<TelemetrySetup>()
    .Add<SearchSetup>()
    .Add<DownloadSetup>();

var app = builder.Build();

app.Setups()
    .Add<SearchEndpointsSetup>()
    .Add<ApplicationSetup>();
```

::: warning Order matters
Logging and telemetry are applied first. The application-level setup is applied last, after every domain has registered its services and endpoints.
:::

Domain setups live in their own domain project. The host only references the setup type, never the individual registrations.

## No service locator

::: danger
Never inject `IServiceProvider` to resolve dependencies on demand. Declare dependencies in the constructor.
:::

Legitimate exceptions are infrastructure factories that must create scoped instances (for example a hosted service creating a scope per unit of work, or an actor DI resolver). Keep them in one place and do not spread them into domain code.

## Options, not manual construction

* Never write `new MyOptions(...)` and register it as a singleton.
* Inject `IOptions<T>` (or `IOptionsMonitor<T>` / `IOptionsSnapshot<T>` when reload semantics are needed) everywhere.
* See [Options Pattern](options-pattern) for binding, validation, and `PostConfigure`.

## Validators live next to options

Register the `IValidateOptions<T>` implementation in the same `Add*` method that registers the options. A reader should find binding, validation, and start-up validation in one place.

```csharp
services.AddOptions<DownloadOptions>().Bind(configuration.GetSection("Download")).ValidateOnStart();
services.AddSingleton<IValidateOptions<DownloadOptions>, DownloadOptionsValidator>();
```

## Lifetimes

| Lifetime | Use for |
|----------|---------|
| Singleton | Stateless services, caches, HTTP client factories |
| Scoped | Per-request state (EF Core `DbContext`) |
| Transient | Lightweight, stateless helpers |

Never capture a scoped service in a singleton. Enable `ValidateScopes` and `ValidateOnBuild` in development to catch it early.
