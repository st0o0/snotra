---
url: /api/Terp.Akka.Hosting.Namespace.md
---
# Terp.Akka.Hosting Namespace

| Type | Summary |
| --- | --- |
| [`ActorRegistrationExtensions`](./Terp.Akka.Hosting.ActorRegistrationExtensions) | Extension methods for registering and applying [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) instances. |
| [`ActorSystemSetup`](./Terp.Akka.Hosting.ActorSystemSetup) | Base class for the setup that owns the one `ActorSystem` of a host: it registers it via Akka.Hosting under [`ActorSystemSetup.ActorSystemName`](./Terp.Akka.Hosting.ActorSystemSetup) and configures it in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup). Only one actor system can be registered per service collection. |
| [`IActorRegistration`](./Terp.Akka.Hosting.IActorRegistration) | Allows a library to declare its actor topology without the host knowing the actor types directly. Register implementations via [`ActorRegistrationExtensions.AddActorRegistration`](./Terp.Akka.Hosting.ActorRegistrationExtensions) and dispatch them in [`ActorSystemSetup.BuildSystem`](./Terp.Akka.Hosting.ActorSystemSetup) with [`ActorRegistrationExtensions.ApplyRegistrations`](./Terp.Akka.Hosting.ActorRegistrationExtensions). |
