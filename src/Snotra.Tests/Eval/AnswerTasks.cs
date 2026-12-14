namespace Snotra.Tests.Eval;

/// <summary>
/// The 12 tasks of the llms set in benchmark/BENCHMARK-PLAN.md (prompts verbatim) with the facts their rubric criteria ask for.
/// A fact is a literal as the fixture page spells it; AnswerTasksTests proves each one is on its page.
/// Rubric criteria that are negative ("not X") are pinned to the page statement that supports them. Every criterion has at
/// least one fact; none is left without one.
/// </summary>
internal static class AnswerTasks
{
    public static IReadOnlyList<AnswerTask> All { get; } =
    [
        new(
            "T01",
            "A `GatewayActor` talks to a flaky external service and throws an exception when a call fails. It should be restarted automatically after a growing delay, not immediately, using the project's foundation library. Show how the `Props` are created with the library's default delay settings, and state what the default minimum delay, maximum delay and random jitter factor are.",
            [
                // 1: BackoffOnFailure (not BackoffOnStop) with a child name
                Terp("/akka/backoff.md", "`BackoffOnFailure` restarts the child when it fails"),
                Terp("/akka/backoff.md", "`childName` | required"),
                // 2: default minimum 3 s and maximum 30 s
                Terp("/akka/backoff.md", "`minBackoff` | 3 seconds"),
                Terp("/akka/backoff.md", "`maxBackoff` | 30 seconds"),
                // 3: default random factor 0.2
                Terp("/akka/backoff.md", "`randomFactor` | `0.2`"),
            ]),
        new(
            "T02",
            "`DownloadManager` is a persistent cluster singleton. When the journal is unavailable it logs the error and stops itself. It should come back automatically after a delay. When it receives a `Shutdown` message and stops itself on purpose, it must not be brought back. Show the `Props` wiring.",
            [
                // 1: BackoffOnStop, not BackoffOnFailure
                Anvil("/akka/supervision.md", "use `BackoffOnStop`, never `BackoffOnFailure`"),
                Terp("/akka/backoff.md", "restarts the child when it stops"),
                // 2: WithFinalStopMessage with a predicate for Shutdown
                Anvil("/akka/supervision.md", "WithFinalStopMessage(msg => msg is Shutdown)"),
                // 3: child name
                Anvil("/akka/supervision.md", "childName: \"download-manager\""),
            ]),
        new(
            "T03",
            "The service must not report that it has started until `MyDb` answers a ping. While the database is down the check should be retried automatically. Show the check and its registration, and say how long the waits between retries are and how long a single check may take before it counts as failed.",
            [
                // 1: IStartupGate with CheckAsync(CancellationToken) returning Task<bool>
                Terp("/terp/gates.md", "Implement `IStartupGate`"),
                Terp("/terp/gates.md", "Task<bool> CheckAsync(CancellationToken cancellationToken)"),
                Terp("/terp/gates.md", "returns `true` when the gate is clear and `false` when it should be checked again later"),
                // 2: AddStartupGate<T>() or AddStartupGate(name, check)
                Terp("/terp/gates.md", "AddStartupGate<TGate>()"),
                Terp("/terp/gates.md", "AddStartupGate(name, check)"),
                // 3: retry delay 1 s, doubles, capped at 30 s
                Terp("/terp/gates.md", "Initial retry delay | 1 second"),
                Terp("/terp/gates.md", "doubles per attempt"),
                Terp("/terp/gates.md", "Maximum retry delay | 30 seconds"),
                // 4: one check limited to 10 s
                Terp("/terp/gates.md", "Time limit for one check | 10 seconds"),
            ]),
        new(
            "T04",
            "`FeedOptions` is bound from the configuration section `Feed`. Rules: `Interval` must be a positive `TimeSpan` and `PageSize` must be between 1 and 1000. The application must refuse to start when a rule is violated, and the error report must list all violated rules at once, each message prefixed with the section name. Show the validator and the registration.",
            [
                // 1: IValidateOptions<FeedOptions>
                Terp("/terp/options.md", "IValidateOptions<FeedOptions>"),
                Anvil("/config/options-pattern.md", "dedicated `IValidateOptions<T>` class"),
                // 2: ValidationFailures with the section name
                Terp("/terp/options.md", "new ValidationFailures(FeedOptions.SectionName)"),
                Anvil("/config/options-pattern.md", "`ValidationFailures` comes from Terp"),
                // 3: Require(condition, message) and failures.ToResult()
                Terp("/terp/options.md", "Require(condition, message)"),
                Terp("/terp/options.md", "failures.ToResult()"),
                // 4: AddOptionsWithValidateOnStart<TOptions, TValidator>() or ValidateOnStart()
                Terp("/terp/options.md", "AddOptionsWithValidateOnStart<TOptions, TValidator>()"),
                Anvil("/config/options-pattern.md", "ValidateOnStart()"),
            ]),
        new(
            "T05",
            "Per-order actors on a single node: an order actor is created when the first message for an order id arrives, a live order actor that sees no message for 5 minutes is stopped, and at most 500 order actors may be alive at once. The actor also stops itself when its order is finished. Show the registration, the message type and how the actor stops itself.",
            [
                // 1: WithEntityRegion<TKey>
                Terp("/akka/entity-region.md", "WithEntityRegion<TKey>()"),
                // 2: PassivationTimeout 5 minutes and MaxEntities 500
                Terp("/akka/entity-region.md", "PassivationTimeout = TimeSpan.FromMinutes(5)"),
                Terp("/akka/entity-region.md", "`MaxEntities` | 0 (unlimited)"),
                // 3: message implements IWithEntityId with string EntityId
                Terp("/akka/entity-region.md", "PlaceOrder(string EntityId, List<Item> Items) : IWithEntityId"),
                // 4: the finished actor sends Passivate to Context.Parent
                Terp("/akka/entity-region.md", "Context.Parent.Tell(Passivate.Instance)"),
                Anvil("/akka/cluster.md", "Context.Parent.Tell(new Passivate(PoisonPill.Instance))"),
            ]),
        new(
            "T06",
            "Inside a `ReceiveActor`: (a) send a `Refresh` message to the actor registered under the marker type `OrderManager`, but do nothing, and throw nothing, when none is registered; (b) when a `Cancel` message arrives, pass it on to the child actor named `worker` so that the child can reply directly to the original sender, and reply `NotFound` to the sender when there is no such child.",
            [
                // 1: TryGetActor<OrderManager>(out ...), send only when true
                Terp("/akka/registry.md", "TryGetActor<OrderManager>(out var manager)"),
                Terp("/akka/registry.md", "TryGetActor<T>(out actor)"),
                // 2: ChildForward("worker", ...), not ChildTell
                Terp("/akka/registry.md", "ChildForward(\"worker\", m)"),
                Terp("/akka/registry.md", "sends it with the sender of the message being processed"),
                // 3: NotFound when ChildForward returns false
                Terp("/akka/registry.md", "Sender.Tell(new NotFound())"),
            ]),
        new(
            "T07",
            "Write the class that registers the host's single actor system under the name `shop` and registers an `OrderManager` actor in it. Then say which characters the system name may contain, and what happens when a second actor system registration is added to the same host.",
            [
                // 1: ActorSystemSetup, ActorSystemName "shop", BuildSystem
                Terp("/akka/actor-system.md", "class ShopActorSystem : ActorSystemSetup"),
                Terp("/akka/actor-system.md", "ActorSystemName => \"shop\""),
                Terp("/akka/actor-system.md", "override void BuildSystem(AkkaConfigurationBuilder builder, IServiceProvider serviceProvider)"),
                // 2: allowed characters
                Terp("/akka/actor-system.md", "start with an ASCII letter or digit"),
                Terp("/akka/actor-system.md", "contain only ASCII letters, digits, `-` and `_`"),
                // 3: a second registration throws InvalidOperationException
                Terp("/akka/actor-system.md", "`Setup` throws an `InvalidOperationException`"),
            ]),
        new(
            "T08",
            "A client retries an HTTP call in a loop. The wait before attempt 0 is 200 ms, it doubles per attempt and never exceeds 10 seconds. Many clients retry the same service, so they must not retry in step. The delays must be repeatable in a unit test. Show the delay policy and the retry loop, and state the range by which the jitter scales the delay.",
            [
                // 1: Backoff.Create with initial delay, multiplier 2, max delay
                Terp("/utilities/resilience.md", "Backoff.Create("),
                Terp("/utilities/resilience.md", "multiplier: 2"),
                // 2: the loop waits with DelayWithJitter(attempt)
                Terp("/utilities/resilience.md", "DelayWithJitter(attempt)"),
                // 3: seeded Random through the random parameter
                Terp("/utilities/resilience.md", "random: new Random(42)"),
                Terp("/utilities/resilience.md", "Pass your own `Random` to make jitter repeatable"),
                // 4: jitter factor between 0.75 and 1.25, capped at the maximum delay
                Terp("/utilities/resilience.md", "random factor between 0.75 and 1.25"),
            ]),
        new(
            "T09",
            "Design the message types for a download domain: a command to pause a download, which can succeed or fail; a query for the detail of a playlist, which can return the detail or fail; and a persisted event for \"the download was paused\". Give the type names and base types, say how the files are organised and whether the responses of the different commands may share one response interface.",
            [
                // 1: command with abstract response record and Completed/Failed
                Anvil("/akka/messaging.md", "`abstract record VerbNounResponse` with `VerbNounCompleted` / `VerbNounFailed`"),
                // 2: query QueryNoun with abstract response and Result/Failed
                Anvil("/akka/messaging.md", "`QueryNoun` (`QueryRuleSetDetail`)"),
                Anvil("/akka/messaging.md", "`abstract record NounResponse` with `NounResult` / `NounFailed`"),
                // 3: Persisted prefix, past tense
                Anvil("/akka/messaging.md", "`Persisted` + past tense"),
                // 4: own response hierarchy per command, no shared base, one file
                Anvil("/akka/messaging.md", "owns its response hierarchy"),
                Anvil("/akka/messaging.md", "responses live in one file"),
            ]),
        new(
            "T10",
            "Add metrics to the `search` domain of an app called `Acme`: count requests, measure how long a search takes, and count failures with a reason. I would also like to tag each measurement with the search text. Show the code and the registration needed so that the metrics are exported through OpenTelemetry.",
            [
                // 1: static class with internal static readonly Meter named App.Domain
                Anvil("/observability/metrics.md", "internal static readonly Meter"),
                // 2: lowercase instrument names, _total counter, _seconds histogram with unit "s"
                Anvil("/observability/metrics.md", "yourapp.<domain>.<metric_name>"),
                Anvil("/observability/metrics.md", "ends with `_total`"),
                Anvil("/observability/metrics.md", "ends with `_seconds`"),
                Anvil("/observability/metrics.md", "unit: \"s\""),
                // 3: AddMeter inside WithMetrics
                Anvil("/observability/metrics.md", "WithMetrics"),
                Anvil("/observability/metrics.md", ".AddMeter("),
                // 4: bounded tag such as reason, query strings must not be tags
                Anvil("/observability/metrics.md", "Never use unbounded values as tags"),
                Anvil("/observability/metrics.md", "query strings"),
            ]),
        new(
            "T11",
            "In an actor `FetchActor` I call `client.GetAsync(url)` and pipe the result to the actor. When the call fails I want the failure logged with the exception and the URL. The actor also runs an Akka stream over the fetched items and I want each element logged. Show the code.",
            [
                // 1: ILoggingAdapter via Context.GetLogger(), no ILogger
                Anvil("/observability/logging.md", "`ILoggingAdapter` via `Context.GetLogger()`"),
                Anvil("/observability/logging.md", "Never inject or use `ILogger` inside an actor"),
                // 2: failure mapped to a message, logged in its handler, not in the PipeTo delegate
                Anvil("/observability/logging.md", "log in the handler that receives it"),
                // 3: exception first, named placeholder, no interpolation
                Anvil("/observability/logging.md", "Pass the exception as the first argument"),
                Anvil("/observability/logging.md", "_log.Error(ex, \"Download {DownloadId} failed\", id)"),
                // 4: the .Log("name") operator
                Anvil("/observability/logging.md", "built-in `.Log(...)` operator"),
            ]),
        new(
            "T12",
            "Order actors must be distributed across the nodes of a cluster and routed by order id. An order actor is stopped after 5 idle minutes. When an order actor crashes it should come back with a delay. Show the actor class name, the region registration, and how the idle stop and the delayed restart are handled.",
            [
                // 1: class name ends with Worker
                Anvil("/akka/cluster.md", "Name them `*Worker`"),
                // 2: WithShardRegion with ShardOptions.PassivateIdleEntityAfter of 5 minutes
                Anvil("/akka/cluster.md", "WithShardRegion<DownloadWorker>("),
                Anvil("/akka/cluster.md", "PassivateIdleEntityAfter = TimeSpan.FromMinutes(5)"),
                // 3: no SetReceiveTimeout for the idle stop
                Anvil("/akka/cluster.md", "Never use `Context.SetReceiveTimeout`"),
                // 4: entity not wrapped in backoff; the region recreates it on the next message
                Anvil("/akka/cluster.md", "Entities are not wrapped in a backoff supervisor"),
                Anvil("/akka/supervision.md", "recreated by its region on the next message"),
            ]),
    ];

    private static AnswerFact Anvil(string path, string literal) => new(literal, "anvil", path);

    private static AnswerFact Terp(string path, string literal) => new(literal, "terp", path);
}
