---
url: /api/Terp.Akka.Hosting.ActorRegistrationExtensions.md
---
# ActorRegistrationExtensions

**Namespace:** [`Terp.Akka.Hosting`](./Terp.Akka.Hosting.Namespace)\
**Full name:** `Terp.Akka.Hosting.ActorRegistrationExtensions`

Extension methods for registering and applying [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) instances.

## Methods

### `AddActorRegistration`

```csharp
AddActorRegistration(IServiceCollection services)
```

Registers `T` as a singleton [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration).

#### Parameters

* `services`: The service collection.

#### Type parameters

* `T`: An [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) implementation with a parameterless constructor.

#### Returns

The service collection, for chaining.

#### Exceptions

* `ArgumentNullException`: `services` is `null`.

### `ApplyRegistrations`

```csharp
ApplyRegistrations(AkkaConfigurationBuilder builder, IServiceProvider provider)
```

Resolves all [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) services and calls [`IActorRegistration.Configure`](./Terp.Akka.Hosting.IActorRegistration) on each, in DI registration order.

#### Parameters

* `builder`: The Akka configuration builder.
* `provider`: The application's service provider.

#### Returns

The builder, for chaining.

#### Exceptions

* `ArgumentNullException`: `builder` or `provider` is `null`.
