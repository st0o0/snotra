---
url: /akka/supervision.md
---

# Supervision Strategies

Supervision decides what happens when a child actor throws. Defaults are good; deviate deliberately.

## Default behavior

| Exception | Directive |
|-----------|-----------|
| `ActorInitializationException` | Stop |
| `ActorKilledException` | Stop |
| `DeathPactException` | Stop |
| Any other `Exception` | Restart |

For most actors this is correct. Do not add a strategy unless the default is wrong for your case.

## Backoff for persistent actors

A backoff supervisor is optional. Wrap an actor when it depends on something external (an HTTP gateway, a gRPC consumer, a stream pipeline) and add more wrappers when production shows failures; there is no rule to wrap every actor.

A persistent singleton is a case where it can pay off. Without a supervisor, a persistent singleton that stops after a persistence failure is not recreated by the `ClusterSingletonManager` until the node restarts or the singleton hands over. A backoff supervisor brings it back by itself after a journal outage. That is the trade-off; the choice is the project's.

If you wrap a persistent actor, use `BackoffOnStop`, never `BackoffOnFailure`. A persistent actor does not throw when the journal fails. After a failed persist or a failed recovery it logs the error and stops itself. A `BackoffOnFailure` supervisor only reacts to a child that throws; when the child terminates itself it stops with it, so no restart ever happens. `BackoffOnStop` restarts the child after the backoff delay whenever the child has terminated, with jitter, so a journal outage does not turn into a restart storm.

```csharp
var props = resolver.Props<DownloadManager>()
    .BackoffOnStop(
        childName: "download-manager",
        minBackoff: TimeSpan.FromSeconds(3),
        maxBackoff: TimeSpan.FromSeconds(30),
        randomFactor: 0.2);
```

Two options matter:

* `configure: o => o.WithDefaultStoppingStrategy()`: by default an exception in the child is handled by the default strategy and restarts it immediately, without delay. Use this option when crashes should also wait for the backoff delay; the failure then stops the child and the supervisor restarts it after the delay.
* `configure: o => o.WithFinalStopMessage(msg => msg is Shutdown)`: without a final stop message, a child that stops itself on purpose (`Context.Stop(Self)`, `PoisonPill`) is started again and again. Set it whenever the actor is ever stopped deliberately.

::: tip Why backoff
Journal outages are usually transient. Immediate restarts create a restart storm that
keeps the database overloaded. Exponential backoff with jitter lets it recover and
prevents many actors from retrying in lockstep.
:::

::: warning Entities are not wrapped
Entities of a shard region or a local entity region are not wrapped in a backoff supervisor.
An entity sends `Passivate` to its parent, which must be the region. Behind a supervisor the
parent would be the supervisor, and the region would not accept the passivation. A stopped
entity is simply recreated by its region on the next message for its ID, without a delay.
:::

`BackoffOnFailure` remains the helper for non-persistent actors that should restart with a delay after a crash, for example a gateway that wraps a flaky external resource.

## Custom SupervisorStrategy

Override only when the default does not fit, for example a parent managing children that wrap flaky external resources.

```csharp
protected override SupervisorStrategy SupervisorStrategy() =>
    new OneForOneStrategy(
        maxNrOfRetries: 3,
        withinTimeRange: TimeSpan.FromMinutes(1),
        decider: Decider.From(ex => ex switch
        {
            HttpRequestException => Directive.Restart,
            ArgumentException    => Directive.Stop,     // bad input will never succeed
            _                    => Directive.Escalate
        }));
```

* `OneForOneStrategy`: only the failing child is affected (the usual choice).
* `AllForOneStrategy`: all siblings restart together; use only when children share inseparable state.
* Always bound retries (`maxNrOfRetries` + `withinTimeRange`), otherwise a poison message loops forever.

## Escalation

`Directive.Escalate` hands the decision to the parent's supervisor. Use it for exceptions the current parent has no business handling.

```csharp
decider: Decider.From(ex => ex switch
{
    TransientIoException => Directive.Restart,
    _ => Directive.Escalate     // unknown: let the grandparent decide
});
```

::: tip Escalation chain
`Worker` fails with an unknown error, `Manager` escalates, the root guardian
restarts or stops the subtree. The further up it travels, the larger the blast radius,
so escalate only genuinely unexpected failures.
:::

## Never suppress errors

::: warning Find the root cause

* Do not catch and swallow exceptions inside `Receive` handlers to "keep the actor alive".
* Do not use `Directive.Resume` to ignore failures; it keeps corrupted state running.
  The one exception is a stream: it may continue after a failing element only through Terp's `.ResumeOnError(log)`, which logs every dropped element. See [Streams](./streams#10-continue-after-a-failing-element-only-with-resumeonerror-log).
* Do not wrap everything in a restart-forever policy to hide a bug.

A crash is information. Let it surface, log it with context, fix the cause.
:::

Prefer typed failure messages for expected failures, and exceptions for unexpected ones:

```csharp
// Expected, recoverable: model it
_client.FetchAsync(url, ct)
    .PipeTo(Self, success: r => new FetchCompleted(r), failure: ex => new FetchFailed(ex));

// Unexpected invariant violation: throw and let supervision handle it
Receive<Apply>(cmd => _state.Apply(cmd) /* throws on corrupt input */);
```

## Guidelines

* Backoff supervisors are optional. If a persistent actor is wrapped: `BackoffOnStop`. Shard and entity-region entities: never wrapped.
* Non-persistent actors that should restart with a delay after a crash: `BackoffOnFailure`.
* Pools and routers: use the router's own strategy, rarely customized.
* Custom strategies: rare, documented with a comment explaining why the default fails.
* Escalate what you cannot handle; never swallow it.
