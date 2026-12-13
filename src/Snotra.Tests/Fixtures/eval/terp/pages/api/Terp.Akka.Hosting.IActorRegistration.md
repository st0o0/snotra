---
url: /api/Terp.Akka.Hosting.IActorRegistration.md
---
# IActorRegistration

**Namespace:** [`Terp.Akka.Hosting`](./Terp.Akka.Hosting.Namespace)\
**Full name:** `Terp.Akka.Hosting.IActorRegistration`

Allows a library to declare its actor topology without the host knowing the actor types directly. Register implementations via [`ActorRegistrationExtensions.AddActorRegistration`](./Terp.Akka.Hosting.ActorRegistrationExtensions) and dispatch them in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup) with [`ActorRegistrationExtensions.ApplyRegistrations`](./Terp.Akka.Hosting.ActorRegistrationExtensions).

## Methods

### `Configure`

```csharp
Configure(AkkaConfigurationBuilder builder, IServiceProvider provider)
```

Configures actors on the builder.

#### Parameters

* `builder`: The Akka configuration builder.
* `provider`: The application's service provider.
