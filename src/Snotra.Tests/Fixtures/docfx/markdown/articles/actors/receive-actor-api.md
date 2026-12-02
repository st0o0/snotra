---
uid: receive-actor-api
title: ReceiveActor API
---
# ReceiveActor API

The Actor Model provides a higher level of abstraction for writing concurrent and distributed systems. It alleviates the developer from having to deal with explicit locking and thread management, making it easier to write correct concurrent and parallel systems. Actors were defined in the 1973 paper by Carl Hewitt but have been popularized by the Erlang language, and used for example at Ericsson with great success to build highly concurrent and reliable telecom systems.

## Creating Actors

> [!NOTE]
> Since Akka.NET enforces parental supervision every actor is supervised and (potentially) the supervisor of its children, it is advisable that you familiarize yourself with [Actor Systems](xref:actor-systems) and [Supervision and Monitoring](xref:supervision) and it may also help to read [Actor References, Paths and Addresses](xref:addressing).

### Defining an Actor Class

In order to use the `Receive()` method inside an actor, the actor must inherit from ReceiveActor. Inside the constructor, add a call to `Receive<T>(Action<T> handler)` for every type of message you want to handle:

Here is an example:

```csharp
public class MyActor: ReceiveActor
{
  private readonly ILoggingAdapter log = Context.GetLogger();

  public MyActor()
  {
    Receive<string>(message => {
      log.Info("Received String message: {0}", message);
      Sender.Tell(message);
    });
