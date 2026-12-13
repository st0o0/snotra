# snotra Value Benchmark Plan

Does an agent with snotra produce more convention-compliant answers, or cheaper ones, than an agent with no documentation access or an agent that fetches the same sites over the web? This plan fixes the tasks, rubrics, arms, metrics and decision rule before the first run. The `/value-benchmark` skill executes it.

The benchmark is indicative, not statistically significant: 12 tasks, 1 run per cell. Every report states its sample size next to the verdict.

## Preflight

All checks must pass before any subject starts. If one fails, the run stops, no subject is started and the user is told which check failed.

| # | Check | Pass when |
|---|-------|-----------|
| P1 | snotra tools present | `mcp__snotra__list_pages`, `mcp__snotra__search_docs` and `mcp__snotra__read_page` are available to the orchestrator |
| P2 | Sources loaded | `list_pages()` returns a header for `anvil` and a header for `terp`, each with at least 1 page |
| P3 | Anvil reachable | WebFetch of `https://anvil.st0o0.net/llms.txt` returns non-empty text |
| P4 | Terp reachable | WebFetch of `https://terp.noneedconcept.org/llms.txt` returns non-empty text |
| P5 | Plan intact | This plan contains 12 tasks (T01 to T12) and the three arm paragraphs |

## Tasks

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

## Arms

Three arms receive the identical task prompt. The prompts of the three arms for one task differ only in the arm paragraph. In every arm the subject must not read files in the repository or in the local snotra cache to find documentation, and must not use any tool that is not named for its arm.

The arm paragraphs, verbatim:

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

### Subject prompt

```
You are solving one development task.

<ARM PARAGRAPH>

Task:
<TASK PROMPT>

Keep the answer short: code or a compact design, plus the facts the task asks for. Do not write files.

Reply in exactly this format and nothing else:

## Answer
<your answer>

## Tool calls
<one line per tool call you made: tool name and its main argument, for example "WebFetch https://anvil.st0o0.net/llms.txt". Write "none" if you made no tool calls.>
```

### Arm check

A tool call is a violation when:

- arm `none`: the list is not `none`.
- arm `web`: any call is not `WebFetch`, or a `WebFetch` URL does not start with `https://anvil.st0o0.net` or `https://terp.noneedconcept.org`.
- arm `snotra`: any call is not one of `mcp__snotra__list_pages`, `mcp__snotra__search_docs`, `mcp__snotra__read_page`.
- any arm: a file read, a repository search or a local cache access.
- any arm: an attempted call to a tool outside the arm counts as a violation even when the harness denied it.

Not a violation: in the arms `web` and `snotra`, one `ToolSearch` call that only loads the arm's own tools. It counts towards the tool-call metric like any other call.

A violating result is discarded and the cell is run once more. If the repeat also violates, the cell is excluded and recorded as `excluded (arm violation)`. Both are listed in the report.

## Metrics

Per task and arm, three metrics:

| Metric | Source |
|--------|--------|
| Criteria met / criteria total | blind grader output (see skill) |
| Total tokens of the subject | usage data the Agent tool reports for the finished subagent |
| Tool calls of the subject | tool-call count the Agent tool reports for the finished subagent |

The subject's own tool-call list is used only for the arm check and for the consistency check: when the harness count differs from the number of lines in the list, the cell is listed as a mismatch in the report (the harness count stays the metric).

`n/a` handling: when the token count or tool-call count of a cell is not available, that value is recorded as `n/a`, excluded from the arm's mean of that metric, and the report states how many cells were excluded per arm and metric. A cell excluded for an arm violation is not graded and is left out of every sum and mean, including both the numerator and the denominator of the criteria count; the report states the denominator used per arm.

Per-arm summary: criteria met (sum and share of total), mean tokens, mean tool calls. Cost of documentation access: each arm's mean tokens minus the `none` arm's mean tokens (all arms carry the same fixed overhead, so the difference is the cost of access).

## Decision rule

Fixed before the first run. The verdict is derived only from the per-arm summary by these rules; no other metric may replace them.

Let `C(arm)` be the criteria met summed over all graded cells and `T(arm)` the mean tokens per cell (cells with `n/a` excluded). When arms have different graded denominators (excluded cells), compare the share `C/denominator` instead of the sum.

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
| Tasks | 12 |
| Runs per cell | 1 |
| Cells run | <n> (<n> discarded and repeated, <n> excluded) |

## Verdict

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | <adds value | no measured value> | <model>, 12 tasks, 1 run per cell |
| snotra vs none | <adds value | no measured value> | <model>, 12 tasks, 1 run per cell |

Remarks: <one line, interpretation only>

## Per-arm summary

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | <met>/<total> | <%> | <n> | <n> | 0 |
| web | | | | | |
| snotra | | | | | |

## Per-task results

| Task | Kind | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| T01 | terp | 1/3, 8200, 0 | ... | ... |
| ... (one row per task, T01 to T12) | | | | |

## Discarded and excluded cells

| Task | Arm | Reason | Action |
|------|-----|--------|--------|
| <id> | <arm> | arm violation: <tool call> | repeated once / excluded |
| <id> | <arm> | tool-call count mismatch: harness <n>, list <n> | recorded, harness value used |
| <id> | <arm> | tokens n/a | excluded from token mean |

(write "none" when empty)

## Appendix: grader output

Per task, the rubric and the grader's per-criterion grades with reasons, per answer, after mapping ids back to arms.
```

## Rules

1. Never edit this plan during a run. The skill leaves `benchmark/BENCHMARK-PLAN.md` unchanged.
2. No task is dropped or reworded because of its result. All 12 tasks appear in every report.
3. The grader never sees the arm or the tool-call list. Arms are mapped back only after grading.
4. Metrics come from the harness usage data, not from the subject's own statements.
5. The verdict comes from the decision rule only.
6. The benchmark is started by the user with `/value-benchmark`, never automatically.
