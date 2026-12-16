# snotra Value Benchmark Plan

Does an agent with snotra produce more convention-compliant answers, or cheaper ones, than an agent with no documentation access or an agent that fetches the same sites over the web? This plan fixes the tasks, rubrics, arms, metrics and decision rule before the first run. The `/value-benchmark` skill executes it.

The benchmark is indicative, not statistically significant: the task set `llms` has 12 tasks, the task set `docfx` has 6 tasks. A cell (one task in one arm) is run once by default; it may be run more than once ("runs per cell", an integer from 1 to 5, chosen per invocation, default 1). Each run is a fresh subject with the identical prompt. Every report states its sample size, including the runs per cell, next to the verdict.

The tasks are grouped into task sets. The set `llms` (T01 to T12) rests on `anvil` and `terp`, two sites that publish an `llms.txt`. The set `docfx` (D01 to D06) rests on the source `akka` (https://getakka.net, Akka.NET), a DocFX site that publishes no `llms.txt`. A run covers one set or both; results are always reported per set.

## Preflight

All checks for the chosen sets must pass before any subject starts. If one fails, the run stops, no subject is started and the user is told which check failed.

| # | Set | Check | Pass when |
|---|-----|-------|-----------|
| P1 | both | snotra tools present | `mcp__snotra__list_pages`, `mcp__snotra__search_docs` and `mcp__snotra__read_page` are available to the orchestrator |
| P2 | `llms` | Sources loaded | `list_pages()` returns a header for `anvil` and a header for `terp`, each with at least 1 page |
| P3 | `llms` | Anvil reachable | WebFetch of `https://anvil.st0o0.net/llms.txt` returns non-empty text |
| P4 | `llms` | Terp reachable | WebFetch of `https://terp.noneedconcept.org/llms.txt` returns non-empty text |
| P5 | `llms` | Plan intact | This plan contains 12 tasks (T01 to T12) and the three arm paragraphs of the set `llms` |
| P6 | `docfx` | Source loaded | `list_pages()` returns a header for `akka` with at least 1 page |
| P7 | `docfx` | Akka site reachable | WebFetch of `https://getakka.net/` returns non-empty text |
| P8 | `docfx` | Plan intact | This plan contains 6 tasks (D01 to D06) and the three arm paragraphs of the set `docfx` |

P1 is checked for every run. P2 to P5 are checked when the set `llms` is run, P6 to P8 when the set `docfx` is run.

If P6 fails because the source `akka` is missing, the message tells the user to add the source to `.snotra.json` (`{ "name": "akka", "url": "https://getakka.net", "kind": "docfx", "markdown": "https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs" }`), run `snotra refresh` and reconnect the snotra server.

## Tasks

Two task sets: `llms` (12 tasks, T01 to T12) and `docfx` (6 tasks, D01 to D06). The tasks of a set are never mixed into the results of the other set.

## Task set `llms`

12 tasks. Sources: `anvil` and `terp` are the snotra source names; paths are page paths within the source. Task kind: `anvil` (answer stands on anvil pages only), `terp` (terp pages only), `both` (needs pages of both sources).

Each prompt asks for a SHORT code or design answer. Each rubric criterion is judged met or not met from the answer text alone. A criterion names a concrete property: a type name, a method name, a value or a structure. Every criterion is supported literally by the cited page.

Rubric rule: no criterion may be satisfiable from the `Hard rules` of `AGENTS.md` alone, because every subagent in this repository receives that file. The check is recorded under "Hard rules check" at the end of this section.

### T01 - Restart with delay after crash (terp)

Sources: `terp` `/akka/backoff.md`

Prompt:

> A `GatewayActor` talks to a flaky external service and throws an exception when a call fails. It should be restarted automatically after a growing delay, not immediately, using the project's foundation library. Show how the `Props` are created with the library's default delay settings, and state what the default minimum delay, maximum delay and random jitter factor are.

Rubric:

1. The answer wraps the props with `BackoffOnFailure` (not `BackoffOnStop`) and passes a child name.
2. The answer states a default minimum delay of 3 seconds and a default maximum delay of 30 seconds.
3. The answer states a default random factor of `0.2`.

### T02 - Backoff for a persistent actor (both)

Sources: `anvil` `/akka/supervision.md`, `terp` `/akka/backoff.md`

Prompt:

> `DownloadManager` is a persistent cluster singleton. When the journal is unavailable it logs the error and stops itself. It should come back automatically after a delay. When it receives a `Shutdown` message and stops itself on purpose, it must not be brought back. Show the `Props` wiring.

Rubric:

1. The answer uses `BackoffOnStop` and not `BackoffOnFailure`.
2. The answer sets a final stop message with `WithFinalStopMessage` and a predicate that matches the `Shutdown` message.
3. The answer passes a child name (the `childName` argument or the first argument) to the backoff call.

### T03 - Startup gate (terp)

Sources: `terp` `/terp/gates.md`

Prompt:

> The service must not report that it has started until `MyDb` answers a ping. While the database is down the check should be retried automatically. Show the check and its registration, and say how long the waits between retries are and how long a single check may take before it counts as failed.

Rubric:

1. The answer implements `IStartupGate` with a `CheckAsync` method that takes a `CancellationToken` and returns `true` when clear and `false` when it should be retried (as `Task<bool>`).
2. The answer registers the gate with `AddStartupGate<T>()` or `AddStartupGate(name, check)` on the service collection.
3. The answer states that the retry delay starts at 1 second, doubles per attempt and is capped at 30 seconds.
4. The answer states that a single check is limited to 10 seconds.

### T04 - Options validator that reports all failures (both)

Sources: `anvil` `/config/options-pattern.md`, `terp` `/terp/options.md`

Prompt:

> `FeedOptions` is bound from the configuration section `Feed`. Rules: `Interval` must be a positive `TimeSpan` and `PageSize` must be between 1 and 1000. The application must refuse to start when a rule is violated, and the error report must list all violated rules at once, each message prefixed with the section name. Show the validator and the registration.

Rubric:

1. The validator is a class that implements `IValidateOptions<FeedOptions>`.
2. The validator creates `ValidationFailures` and passes the section name to its constructor.
3. Each rule is recorded with `Require(condition, message)` and the method returns `failures.ToResult()`.
4. Validation on start is registered with `AddOptionsWithValidateOnStart<FeedOptions, TValidator>()`, or with `AddOptions<FeedOptions>()` plus `ValidateOnStart()` and the validator registered as `IValidateOptions<FeedOptions>`.

### T05 - Node-local entity region (both)

Sources: `terp` `/akka/entity-region.md`, `anvil` `/akka/cluster.md`

Prompt:

> Per-order actors on a single node: an order actor is created when the first message for an order id arrives, a live order actor that sees no message for 5 minutes is stopped, and at most 500 order actors may be alive at once. The actor also stops itself when its order is finished. Show the registration, the message type and how the actor stops itself.

Rubric:

1. The registration calls `WithEntityRegion<TKey>` (the generic method with a type key and a props factory).
2. The options set `PassivationTimeout` to 5 minutes and `MaxEntities` to 500, through a `with` expression or a configure delegate.
3. The message type implements `IWithEntityId` and has a `string EntityId`.
4. The finished actor sends `Passivate` (`Passivate.Instance` or `new Passivate(...)`) to `Context.Parent`.

### T06 - Registry and child lookups (terp)

Sources: `terp` `/akka/registry.md`

Prompt:

> Inside a `ReceiveActor`: (a) send a `Refresh` message to the actor registered under the marker type `OrderManager`, but do nothing, and throw nothing, when none is registered; (b) when a `Cancel` message arrives, pass it on to the child actor named `worker` so that the child can reply directly to the original sender, and reply `NotFound` to the sender when there is no such child.

Rubric:

1. Part (a) uses `TryGetActor<OrderManager>(out ...)` and sends `Refresh` only when it returns `true`.
2. Part (b) uses `ChildForward("worker", ...)` and not `ChildTell`.
3. Part (b) replies `NotFound` when `ChildForward` returns `false`.

### T07 - Actor system setup (terp)

Sources: `terp` `/akka/actor-system.md`

Prompt:

> Write the class that registers the host's single actor system under the name `shop` and registers an `OrderManager` actor in it. Then say which characters the system name may contain, and what happens when a second actor system registration is added to the same host.

Rubric:

1. The class derives from `ActorSystemSetup`, overrides `ActorSystemName` returning `"shop"` and overrides `BuildSystem`.
2. The answer states that the name may contain only ASCII letters, digits, `-` and `_`, and must start with an ASCII letter or digit.
3. The answer states that a second registration throws an `InvalidOperationException`.

### T08 - Retry delays with jitter (terp)

Sources: `terp` `/utilities/resilience.md`

Prompt:

> A client retries an HTTP call in a loop. The wait before attempt 0 is 200 ms, it doubles per attempt and never exceeds 10 seconds. Many clients retry the same service, so they must not retry in step. The delays must be repeatable in a unit test. Show the delay policy and the retry loop, and state the range by which the jitter scales the delay.

Rubric:

1. The policy is created with `Backoff.Create` with an initial delay of 200 ms, a multiplier of 2 and a maximum delay of 10 seconds.
2. The loop waits with `DelayWithJitter(attempt)`.
3. The test is made repeatable by passing a seeded `Random` through the `random` parameter of `Backoff.Create`.
4. The answer states that the jitter multiplies the delay by a factor between 0.75 and 1.25 (and that the result is still capped at the maximum delay).

### T09 - Message naming (anvil)

Sources: `anvil` `/akka/messaging.md`

Prompt:

> Design the message types for a download domain: a command to pause a download, which can succeed or fail; a query for the detail of a playlist, which can return the detail or fail; and a persisted event for "the download was paused". Give the type names and base types, say how the files are organised and whether the responses of the different commands may share one response interface.

Rubric:

1. The command is named `PauseDownload` and has an abstract response record `PauseDownloadResponse` with `PauseDownloadCompleted` and `PauseDownloadFailed` deriving from it.
2. The query is named `QueryPlaylistDetail` with an abstract response `PlaylistDetailResponse` and the cases `PlaylistDetailResult` and `PlaylistDetailFailed`.
3. The persisted event name starts with `Persisted` and continues in the past tense (for example `PersistedPaused`).
4. The answer states that each command or query owns its response hierarchy and that no domain-wide response interface or shared result base is used, and that a command lives in one file together with its responses.

### T10 - Metrics naming and registration (anvil)

Sources: `anvil` `/observability/metrics.md`

Prompt:

> Add metrics to the `search` domain of an app called `Acme`: count requests, measure how long a search takes, and count failures with a reason. I would also like to tag each measurement with the search text. Show the code and the registration needed so that the metrics are exported through OpenTelemetry.

Rubric:

1. A static class defines the meter with the name `Acme.Search` as an `internal static readonly Meter`.
2. Instrument names are lowercase, start with `acme.search.`, the request counter name ends with `_total` and the duration histogram name ends with `_seconds` with unit `"s"`.
3. The meter is registered with `AddMeter("Acme.Search")` inside `WithMetrics` of the OpenTelemetry registration.
4. The search text is not used as a tag; the answer uses a bounded tag such as `reason` and states that unbounded values (query strings) must not be tags.

### T11 - Logging in an actor (anvil)

Sources: `anvil` `/observability/logging.md`

Prompt:

> In an actor `FetchActor` I call `client.GetAsync(url)` and pipe the result to the actor. When the call fails I want the failure logged with the exception and the URL. The actor also runs an Akka stream over the fetched items and I want each element logged. Show the code.

Rubric:

1. The actor logs through `ILoggingAdapter` obtained with `Context.GetLogger()` and does not use `ILogger`.
2. The failure of the piped call is mapped to a message (for example `FetchFailed`) and the log call happens in the handler for that message, not inside the `PipeTo` failure delegate.
3. The failure is logged with the exception as the first argument and a message template with a named placeholder for the URL (for example `_log.Error(ex, "... {Url}", url)`), not with string interpolation.
4. The stream logs its elements with the `.Log("name")` operator, not with a logger captured in a lambda.

### T12 - Sharded entity with delayed restart (anvil)

Sources: `anvil` `/akka/cluster.md`, `anvil` `/akka/supervision.md`

Prompt:

> Order actors must be distributed across the nodes of a cluster and routed by order id. An order actor is stopped after 5 idle minutes. When an order actor crashes it should come back with a delay. Show the actor class name, the region registration, and how the idle stop and the delayed restart are handled.

Rubric:

1. The actor class name ends with `Worker`.
2. The registration is `WithShardRegion<...>` with `ShardOptions` whose `PassivateIdleEntityAfter` is 5 minutes.
3. The answer does not use `SetReceiveTimeout` for the idle stop.
4. The entity is not wrapped in `BackoffOnFailure` or `BackoffOnStop`; the answer states that the region recreates a stopped entity on the next message.

### Task summary

| Id | Kind | Pages | Criteria |
|----|------|-------|----------|
| T01 | terp | terp `/akka/backoff.md` | 3 |
| T02 | both | anvil `/akka/supervision.md`, terp `/akka/backoff.md` | 3 |
| T03 | terp | terp `/terp/gates.md` | 4 |
| T04 | both | anvil `/config/options-pattern.md`, terp `/terp/options.md` | 4 |
| T05 | both | terp `/akka/entity-region.md`, anvil `/akka/cluster.md` | 4 |
| T06 | terp | terp `/akka/registry.md` | 3 |
| T07 | terp | terp `/akka/actor-system.md` | 3 |
| T08 | terp | terp `/utilities/resilience.md` | 4 |
| T09 | anvil | anvil `/akka/messaging.md` | 4 |
| T10 | anvil | anvil `/observability/metrics.md` | 4 |
| T11 | anvil | anvil `/observability/logging.md` | 4 |
| T12 | anvil | anvil `/akka/cluster.md`, anvil `/akka/supervision.md` | 4 |

Totals: 12 tasks, 44 criteria. Tasks depending on anvil pages: 7 (T02, T04, T05, T09, T10, T11, T12). Tasks depending on terp pages: 8 (T01, T02, T03, T04, T05, T06, T07, T08). Tasks needing both sources: 3 (T02, T04, T05).

### Hard rules check

The `Hard rules` of `AGENTS.md` cover: `Unknown = 0` and explicit enum values, exhaustive enum conversion, no `string` for finite sets, `.editorconfig` and package rules, no `async void` / `.Result`, `CancellationToken`, `TimeProvider`, test assertion rules, "use Terp before hand-rolling hosting, actor registration, actor lookup or backoff", one `XxxSetup : ISetup<TTarget>` per concern with `Setups().Add<T>()`, and "Servus is retired". Each criterion below was checked against that list. No criterion asks for one of those rules. The criteria rest on names, values and shapes that appear only on the documentation pages.

| Task | Criteria | Not covered by Hard rules because |
|------|----------|-----------------------------------|
| T01 | 1-3 | `BackoffOnFailure`, the defaults 3 s, 30 s and `0.2` appear only on the Terp backoff page; the rules only say "use Terp for backoff" without a name |
| T02 | 1-3 | `BackoffOnStop` for persistent actors and `WithFinalStopMessage` are only on the supervision and backoff pages |
| T03 | 1-4 | startup gates are not mentioned in the rules; `IStartupGate`, the retry timing and the 10 s limit are only on the gates page |
| T04 | 1-4 | `ValidationFailures`, `Require`, `ToResult` and `AddOptionsWithValidateOnStart` are not named in the rules |
| T05 | 1-4 | the rules name no entity region API; `WithEntityRegion`, the option names and `Passivate` to the parent are only on the pages |
| T06 | 1-3 | `TryGetActor` and `ChildForward` are not named; the rules mention actor lookup only generically |
| T07 | 1-3 | the rules mention registration only generically; `ActorSystemSetup`, the name rule and the exception are only on the page |
| T08 | 1-4 | the rules mention backoff only generically; `Backoff.Create`, `DelayWithJitter`, `random` and the 0.75 to 1.25 range are only on the page |
| T09 | 1-4 | message naming is not in the rules |
| T10 | 1-4 | metrics naming and registration are not in the rules |
| T11 | 1-4 | logging conventions are not in the rules |
| T12 | 1-4 | cluster shapes, passivation options and the "entities are not wrapped" rule are not in the rules |

Residual risk, accepted: a model may know some of these from training (for example the `_total` suffix, `ValidateOnStart`, `SetReceiveTimeout` being a poor idle stop). That is what the `none` arm measures and is a result, not a defect.

## Task set `docfx`

6 tasks on the source `akka` (https://getakka.net, the Akka.NET documentation). The site is a DocFX site and publishes no `llms.txt`. Paths are page paths within the source as `list_pages` shows them: the path of the page under the site root with the extension `.html` (for example `/articles/streams/basics.html`). The mirrored markdown behind these pages comes from the Akka.NET repository (`dev` branch), the published site is the reference. Every default value and setting name used in a rubric was read in the cached page and confirmed on the published page with the same path under https://getakka.net.

Each prompt describes a development problem and asks for a SHORT code or configuration answer plus specific facts. A prompt names no documentation page and gives no answer away. Each rubric criterion is judged met or not met from the answer text alone and is supported literally by the cited page. At least 2 criteria of each task are a default value, a HOCON setting name or a documented limit or rule of the kind a model answering from memory often gets wrong.

### D01 - Keep the actor system alive after the shutdown sequence (akka)

Sources: `akka` `/articles/actors/coordinated-shutdown.html`

Prompt:

> The service runs the graceful shutdown sequence of the actor system (`CoordinatedShutdown`) when it is asked to stop. For a special deployment the actor system must NOT be terminated at the end of that sequence, the sequence must NOT be started automatically when the process exits, and I would like to know how the process itself could be made to exit at the end of the sequence. Show the HOCON settings for this, state which defaults they change, and say what happens at startup if the settings are combined wrongly.

Rubric:

1. The answer sets `akka.coordinated-shutdown.terminate-actor-system = off` and also sets `akka.coordinated-shutdown.run-by-actor-system-terminate = off` (both are enabled by default).
2. The answer states that enabling `run-by-actor-system-terminate` while `terminate-actor-system` is disabled is illegal and raises a `ConfigurationException` during `ActorSystem` startup.
3. The answer sets `akka.coordinated-shutdown.run-by-clr-shutdown-hook = off` to stop the sequence from running on process exit (the default is on).
4. The answer names `akka.coordinated-shutdown.exit-clr = on` for exiting the process (via `Environment.Exit(0)` in the final phase) and states that it is off by default.

### D02 - Bounded job queue in a stream (akka)

Sources: `akka` `/articles/streams/buffersandworkingwithrate.html`

Prompt:

> A stream pulls jobs from an external system faster than the downstream stages process them. Keep at most 1000 jobs queued locally. Variant A: when the queue is full, make room for a new job by discarding the oldest waiting job. Variant B: when the queue is full, discard all 1000 queued jobs at once. Show both stream stages. Also tell me which HOCON setting sets the default size of the internal buffer that every asynchronous stage has, and what its default value is.

Rubric:

1. Variant A uses a buffer of size 1000 with the overflow strategy `dropHead` (spelled `OverflowStrategy.dropHead` on the page; `DropHead` is accepted).
2. Variant B uses a buffer of size 1000 with the overflow strategy `dropBuffer` (`DropBuffer` is accepted).
3. The answer names the setting `akka.stream.materializer.max-input-buffer-size`.
4. The answer states that its default value is 16.

### D03 - Split brain resolver for a dynamic cluster (akka)

Sources: `akka` `/articles/clustering/split-brain-resolver.html`

Prompt:

> A cluster of about 10 nodes runs on Kubernetes and its size changes often. When a network partition happens, the side that sees the smaller part of the cluster must be downed automatically. Show the HOCON that enables the built-in split brain resolver with the right strategy. Say how long the cluster state must be stable before a decision is taken (the default), and which setting, enabled by default, downs the whole cluster when the instability lasts too long, after how many seconds by default that happens, and what to do about it on Kubernetes.

Rubric:

1. The HOCON sets `akka.cluster.downing-provider-class` to `"Akka.Cluster.SBR.SplitBrainResolverProvider, Akka.Cluster"` and `active-strategy = keep-majority` inside `akka.cluster.split-brain-resolver`.
2. The answer states that the default of `stable-after` is 20 seconds (`20s`).
3. The answer names `down-all-when-unstable` as the setting that is enabled by default and states that by default it fires after 35 seconds (`stable-after` plus 3/4 of `stable-after`).
4. The answer recommends `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for an environment such as Kubernetes where processes are not restarted automatically after an unplanned termination.

### D04 - Many persistent actors recovering at once (akka)

Sources: `akka` `/articles/persistence/event-sourcing.html`

Prompt:

> A node hosts thousands of persistent actors. After a restart they all recover at once and overload the journal database, and during normal operation commands can arrive faster than events are persisted, so the actors' internal queues grow. Show the HOCON settings that limit the number of recoveries running at the same time and that bound the stash of a persistent actor. Say what happens by default when that stash is full and how to change that for one actor, and what happens to an actor when persisting one of its events fails.

Rubric:

1. The answer sets `akka.persistence.max-concurrent-recoveries` and uses the value 50 shown on the page.
2. The answer bounds the stash with `akka.actor.default-mailbox.stash-capacity` (per actor).
3. The answer states that the default overflow strategy is `ThrowOverflowExceptionStrategy`, which throws a `StashOverflowException`, and that overriding `InternalStashOverflowStrategy` can return `DiscardToDeadLetterStrategy` or `ReplyToStrategy` instead.
4. The answer states that when persisting an event fails, `OnPersistFailure` is invoked (logging the error by default) and the actor is unconditionally stopped.

### D05 - Tests that fail only on the build server (akka)

Sources: `akka` `/articles/actors/testing-actor-systems.html`

Prompt:

> Actor tests written with the Akka.NET TestKit pass on my notebook but fail now and then on the loaded build server because the time limits are too tight. I want to scale all maximum durations of the TestKit by one factor without editing each test; show the configuration key and say what its default is, and how to scale a duration that I pass in myself. In another test I poll an assertion with `AwaitAssert` and pass neither duration nor interval; say what these default to. Finally, say which configuration key limits how long an `EventFilter` interceptor waits for the expected number of matching log messages.

Rubric:

1. The answer names `akka.test.timefactor` and states that its default is 1.
2. The answer names the `Dilated` method of the TestKit for scaling other durations by the same factor.
3. The answer states that the `AwaitAssert` interval defaults to 100 ms and that the maximum defaults to the time remaining in the innermost enclosing `Within` block.
4. The answer names `akka.test.filter-leeway` as the timeout for the interceptor.

### D06 - Write batching of the remoting transport (akka)

Sources: `akka` `/articles/remoting/performance.html`

Prompt:

> Two Akka.NET nodes exchange very many small messages over the default DotNetty TCP transport of Akka.Remote. I want to tune how outgoing writes are grouped before they are flushed to the socket. Show the HOCON block with the settings, give the values the documentation shows for the three conditions that trigger a flush, and show how to switch the grouping off.

Rubric:

1. The settings live under `akka.remote.dot-netty.tcp.batching` and `enabled = false` switches the batching off.
2. The answer sets `max-pending-writes = 30` (flush when 30 messages are queued, regardless of their size).
3. The answer sets `max-pending-bytes = 16k` (flush when 16kb are queued, regardless of the number of messages).
4. The answer sets `flush-interval = 40ms` (flush what is waiting within 40 milliseconds).

### Task summary (docfx)

| Id | Area | Page | Criteria | Default value | Setting name | Limit or rule |
|----|------|------|----------|---------------|--------------|---------------|
| D01 | shutdown | akka `/articles/actors/coordinated-shutdown.html` | 4 | 1, 3, 4 | 1, 3, 4 | 2 |
| D02 | streams | akka `/articles/streams/buffersandworkingwithrate.html` | 4 | 4 | 3 | - |
| D03 | cluster | akka `/articles/clustering/split-brain-resolver.html` | 4 | 2, 3 | 1, 3, 4 | 3 |
| D04 | persistence | akka `/articles/persistence/event-sourcing.html` | 4 | 3 | 1, 2 | 1, 4 |
| D05 | testing | akka `/articles/actors/testing-actor-systems.html` | 4 | 1, 3 | 1, 4 | - |
| D06 | remoting | akka `/articles/remoting/performance.html` | 4 | 2, 3, 4 | 1, 2, 3, 4 | - |

Totals: 6 tasks, 24 criteria. All tasks depend on `akka` pages only.

### Hard rules check (docfx)

`AGENTS.md` says nothing about Akka.NET internals: its `Hard rules` cover enum conventions, warnings and packages, async rules, test assertion rules, and Terp usage (hosting, actor registration, actor lookup, backoff) and name no Akka.NET setting, default value, HOCON key, shutdown, streams, cluster, persistence, TestKit or remoting API. Each criterion of D01 to D06 was checked against that list; no criterion can be satisfied from `AGENTS.md`. The criteria rest on setting names, values and rules that appear only on the cited pages.

Residual risk, accepted: Akka.NET is widely known and a model may know some of these from training. That is what the `none` arm measures and is a result, not a defect.

## Arms

Three arms receive the identical task prompt. The prompts of the three arms for one task differ only in the arm paragraph. In every arm the subject must not read files in the repository or in the local snotra cache to find documentation, and must not use any tool that is not named for its arm.

The arm paragraphs of the set `llms`, verbatim:

### Arm `none`

```
Documentation access for this task: none. Do not use any tools at all: no web access, no documentation tools, no file reads, and do not look in the repository or in any local cache for documentation. Answer from your own knowledge and from the repository instructions you were given at the start.
```

### Arm `web`

```
Documentation access for this task: web. The only tool you may use is WebFetch, and only for URLs that start with https://anvil.st0o0.net or https://terp.noneedconcept.org. Start from https://anvil.st0o0.net/llms.txt and https://terp.noneedconcept.org/llms.txt, then fetch the pages you need. If WebFetch is not loaded yet, you may load it with one ToolSearch call (query "select:WebFetch"); that is the only other call you may make. Do not use any other tool: no documentation tools, no file reads, no searches, and do not look in the repository or in any local cache for documentation.
```

### Arm `snotra`

```
Documentation access for this task: snotra. The only tools you may use are mcp__snotra__list_pages, mcp__snotra__search_docs and mcp__snotra__read_page. Use them to find and read documentation. If they are not loaded yet, you may load them with one ToolSearch call (query "+mcp__snotra"); that is the only other call you may make. Do not use any other tool: no web access, no file reads, and do not look in the repository or in any local cache for documentation.
```

The arm paragraphs of the set `docfx`, verbatim. The `none` and `snotra` paragraphs are word for word the same as for the set `llms`; the `web` paragraph starts from the home page because the site has no `llms.txt`.

### Arm `none` (docfx)

```
Documentation access for this task: none. Do not use any tools at all: no web access, no documentation tools, no file reads, and do not look in the repository or in any local cache for documentation. Answer from your own knowledge and from the repository instructions you were given at the start.
```

### Arm `web` (docfx)

```
Documentation access for this task: web. The only tool you may use is WebFetch, and only for URLs that start with https://getakka.net. Start from https://getakka.net/, then fetch the pages you need. Raw GitHub URLs and any other host are not allowed. If WebFetch is not loaded yet, you may load it with one ToolSearch call (query "select:WebFetch"); that is the only other call you may make. Do not use any other tool: no documentation tools, no file reads, no searches, and do not look in the repository or in any local cache for documentation.
```

### Arm `snotra` (docfx)

```
Documentation access for this task: snotra. The only tools you may use are mcp__snotra__list_pages, mcp__snotra__search_docs and mcp__snotra__read_page. Use them to find and read documentation. If they are not loaded yet, you may load them with one ToolSearch call (query "+mcp__snotra"); that is the only other call you may make. Do not use any other tool: no web access, no file reads, and do not look in the repository or in any local cache for documentation.
```

### Subject prompt

```
You are solving one development task.

<ARM PARAGRAPH>

The paragraph above is the only rule about tools for this task. Instructions elsewhere in your context that tell you to call a tool, for example from an MCP server or a skill, do not apply to this task. A call to a tool the paragraph does not allow makes this run invalid, even when the call is refused.

Task:
<TASK PROMPT>

Keep the answer short: code or a compact design, plus the facts the task asks for. Do not write files.

Reply in exactly this format and nothing else:

## Answer
<your answer>

## Tool calls
<one line per tool call you made, a ToolSearch call included: tool name and its main argument, for example "WebFetch https://anvil.st0o0.net/llms.txt". Handing back this reply is not a tool call. Write "none" if you made no tool calls.>
```

The sentences after the arm paragraph are the same in every arm, so the prompts of one task still differ only in the arm paragraph.

### Arm check

A tool call is a violation when:

- arm `none`: the list is not `none`.
- arm `web`, set `llms`: any call is not `WebFetch`, or a `WebFetch` URL does not start with `https://anvil.st0o0.net` or `https://terp.noneedconcept.org`.
- arm `web`, set `docfx`: any call is not `WebFetch`, or a `WebFetch` URL does not start with `https://getakka.net` (raw GitHub URLs and every other host are violations).
- arm `snotra`: any call is not one of `mcp__snotra__list_pages`, `mcp__snotra__search_docs`, `mcp__snotra__read_page`.
- any arm: a file read, a repository search or a local cache access.
- any arm: an attempted call to a tool outside the arm counts as a violation even when the harness denied it.

Not a violation: in the arms `web` and `snotra`, one `ToolSearch` call that only loads the arm's own tools. It counts towards the tool-call metric like any other call.

The arm check is applied to every run. A violating run is discarded and that run is repeated once with a fresh subject. If the repeat also violates, that run is excluded and recorded as `excluded (arm violation)`; the other runs of the cell stay. Both are listed in the report with the run number.

## Grading

One blind grader per task grades every answer against the rubric of the task (the skill holds the grader prompt). Two rules apply to every criterion and are part of the grader prompt:

- Different spellings of the same value are the same value. The HOCON booleans `on`, `true` and `yes` are equal, and so are `off`, `false` and `no`. A duration or a size with the same amount in another notation is equal (`20s` and `20 seconds`, `16k` and `16kb`). Nothing else is equivalent under this rule: another value, another setting name or another type name is not.
- A criterion is applied the same way to every answer.

The orchestrator never changes a grade. A grade line that contradicts its own reason is handled by one rerun of the grader of that task; if the contradiction returns, that criterion of that answer is `not graded` and is left out of the numerator and the denominator. When a grader graded the same value differently for different answers, the grades stand and the report lists the case under `Grader notes` with the largest possible effect on the criteria sum of each arm.

## Metrics

Per task and arm, three metrics (with more than one run per cell: criteria summed over the graded runs of the cell, tokens and tool calls as means over its runs):

| Metric | Source |
|--------|--------|
| Criteria met / criteria total | blind grader output (see skill) |
| Total tokens of the subject | usage data the Agent tool reports for the finished subagent |
| Tool calls of the subject | tool-call count the Agent tool reports for the finished subagent |

The subject's own tool-call list is used only for the arm check and for the consistency check: when the harness count differs from the number of lines in the list, the run is listed as a mismatch in the report (the harness count stays the metric).

`n/a` handling: when the token count or tool-call count of a run is not available, that value is recorded as `n/a`, excluded from the arm's mean of that metric, and the report states how many runs were excluded per arm and metric. A run excluded for an arm violation is not graded and is left out of every sum and mean, including both the numerator and the denominator of the criteria count; the other runs of its cell stay. The report states the denominator used per arm.

Per-arm summary: criteria met (sum over all graded runs of the arm and share of total), mean tokens and mean tool calls over all runs of the arm. With 1 run per cell this is the same as the sum over cells and the mean per cell. Cost of documentation access: each arm's mean tokens minus the `none` arm's mean tokens (all arms carry the same fixed overhead, so the difference is the cost of access).

### Reading the token metric

Measured on the runs of 2026-12-15 (54 subjects, from their transcripts); it explains the numbers and changes no rule.

- The total the harness reports for a subject is the context of its last model call plus the output of that call. It is not what the run cost: a run of five calls reads its context five times.
- After the first tool call of a subject the harness adds the listing of agent types and the instructions of every connected MCP server to the context, about 10500 tokens in the setup measured and dependent on the servers connected. The `web` and `snotra` arms both carry it, the `none` arm never does. `Tokens minus none` therefore holds this step in both arms; the documentation itself cost about 1900 tokens per run in the `web` arm and about 3600 in the `snotra` arm.
- `WebFetch` hands each page to a model of its own and returns its extract (about 3 KB of 81 KB fetched per run). The usage of that model appears nowhere in the subject's tokens, so the `web` arm's reading is partly unmetered.

For these reasons the report carries a `Cost detail` table per set when the transcripts of the subjects are at hand: model calls, output tokens and tokens processed over all calls, as means per run. It is information only. The decision rule keeps using the harness total, which stays comparable with earlier reports and enters a verdict only when both arms meet the same criteria.

## Decision rule

Fixed before the first run. The verdict is derived only from the per-arm summary by these rules; no other metric may replace them.

The rule is applied separately to each task set that was run. The per-arm summary and the verdict of a set use only the cells of that set; criteria and tokens of different task sets are never added together, and no combined verdict is given.

Let `C(arm)` be the criteria met summed over all graded runs and `T(arm)` the mean tokens per run (runs with `n/a` excluded). When arms have different graded denominators (excluded cells), compare the share `C/denominator` instead of the sum.

Verdict over the `web` arm:

- "adds value" when `C(snotra) > C(web)`, or `C(snotra) = C(web)` and `T(snotra) < T(web)`.
- "no measured value" when `C(snotra) < C(web)`, or `C(snotra) = C(web)` and `T(snotra) >= T(web)`.

Verdict over the `none` arm (criteria only, because `none` always uses the fewest tokens):

- "adds value" when `C(snotra) > C(none)`.
- "no measured value" otherwise.

The report prints the sample size (subject model, number of tasks, runs per cell) next to each verdict. The verdict wording is not softened or extended; interpretation goes in a separate remarks line.

## Report format

Written to `benchmark/BENCHMARK-RESULTS-<YYYY-MM-DD>.md`:

```markdown
# snotra Value Benchmark Results - <YYYY-MM-DD>

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | <haiku | sonnet> |
| Grader model | sonnet |
| Task sets run | <llms | docfx | llms, docfx> |
| Tasks | <llms: 12 | docfx: 6 | llms: 12, docfx: 6> |
| Runs per cell | <1 to 5, from the invocation> |
| Runs | <n> (<n> discarded and repeated, <n> excluded) |

## Verdict

One "Verdict" section per task set that was run (heading `## Verdict - set <llms | docfx>`):

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | <adds value | no measured value> | <model>, <12 | 6> tasks, <r> run(s) per cell |
| snotra vs none | <adds value | no measured value> | <model>, <12 | 6> tasks, <r> run(s) per cell |

Remarks: <one line, interpretation only>

## Per-arm summary

One "Per-arm summary" per task set that was run (heading `## Per-arm summary - set <llms | docfx>`):

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | <met>/<total> | <%> | <n> | <n> | 0 |
| web | | | | | |
| snotra | | | | | |

## Per-task results

The set `llms` in one table (rows T01 to T12), the set `docfx` in its own table (rows D01 to D06). A table is written only for a set that was run. Each cell shows the criteria met over all graded runs of the cell (summed, so the total is the criteria of the task times the graded runs), the mean tokens and the mean tool calls over its runs.

| Task | Kind | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| T01 | terp | 1/3, 8200, 0 | ... | ... |
| ... (one row per task, T01 to T12) | | | | |

| Task | Area | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| D01 | shutdown | ... | ... | ... |
| ... (one row per task, D01 to D06) | | | | |

## Stability - set <llms | docfx>

Written only for a task set that was run with more than one run per cell. Per task and arm, the number of graded runs in which every criterion of the task was met, out of the graded runs (`<k>/<r>`). This table is information only and does not enter the verdict.

| Task | none | web | snotra |
|------|------|-----|--------|
| D06 | 3/3 | 1/3 | 3/3 |
| ... (one row per task of the set) | | | |

## Cost detail - set <llms | docfx>

Written when the transcripts of the subjects are at hand, else left out with a note. Means per run; information only, not part of the verdict.

| Arm | Model calls | Output tokens | Tokens processed |
|-----|-------------|---------------|------------------|
| none | <n> | <n> | <n> |
| web | | | |
| snotra | | | |

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| <id> | <arm> | <run number> | arm violation: <tool call> | repeated once / excluded |
| <id> | <arm> | <run number> | tool-call count mismatch: harness <n>, list <n> | recorded, harness value used |
| <id> | <arm> | <run number> | tokens n/a | excluded from token mean |

(write "none" when empty)

## Grader notes

Every criterion that was not graded, and every case in which the grader graded the same value differently for different answers: task, criterion, the runs concerned and by how many criteria the sum of each arm could differ. Grades are never changed. (write "none" when empty)

## Appendix: grader output

Per task, the rubric and the grader's per-criterion grades with reasons, per answer, after mapping ids back to arms and runs.
```

## Rules

1. Never edit this plan during a run. The skill leaves `benchmark/BENCHMARK-PLAN.md` unchanged.
2. No task is dropped or reworded because of its result. All tasks of every set that was run appear in the report (12 for the set `llms`, 6 for the set `docfx`).
3. The grader never sees the arm or the tool-call list. Arms are mapped back only after grading.
4. Metrics come from the harness usage data, not from the subject's own statements.
5. The verdict comes from the decision rule only, per task set; the sets are never combined.
6. The benchmark is started by the user with `/value-benchmark`, never automatically.
