---
url: /api/Terp.Akka.Hosting.ActorSystemSetup.md
---
# ActorSystemSetup

**Namespace:** [`Terp.Akka.Hosting`](./Terp.Akka.Hosting.Namespace)\
**Full name:** `Terp.Akka.Hosting.ActorSystemSetup`

Base class for the setup that owns the one `ActorSystem` of a host: it registers it via Akka.Hosting under [`ActorSystemSetup.ActorSystemName`](./Terp.Akka.Hosting.ActorSystemSetup) and configures it in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup). Only one actor system can be registered per service collection.

## Properties

### `ActorSystemName`

Gets the name of the actor system: letters, digits, '-' and '\_', starting with a letter or digit.

## Methods

### `Setup`

```csharp
Setup(IServiceCollection, SetupContext)
```

#### Exceptions

* `ArgumentNullException`: `services` or `context` is `null`.
* `ArgumentException`: [`ActorSystemSetup.ActorSystemName`](./Terp.Akka.Hosting.ActorSystemSetup) is null, empty, whitespace, does not start with a letter or digit, or contains characters other than letters, digits, '-' and '\_'.
* `InvalidOperationException`: An `ActorSystem` is already registered; a second registration would silently replace the first.

### `BuildSystem`

```csharp
BuildSystem(AkkaConfigurationBuilder builder, IServiceProvider serviceProvider)
```

Configures the actor system.

#### Parameters

* `builder`: The Akka configuration builder.
* `serviceProvider`: The application's service provider.
