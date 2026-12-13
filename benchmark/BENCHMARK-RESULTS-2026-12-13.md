# snotra Value Benchmark Results - 2026-12-13

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Tasks | 12 |
| Runs per cell | 1 |
| Cells run | 39 (3 discarded and repeated, 1 excluded) |
| snotra version | 0.1.0-local.20261213 (ranking from `improve-search-ranking`) |

## Verdict

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 12 tasks, 1 run per cell |
| snotra vs none | adds value | haiku, 12 tasks, 1 run per cell |

Remarks: against `web` the margin is one criterion in each arm (43/44 against 39/40, compared as shares because one `web` cell is excluded), so the two arms are level on correctness; snotra needed fewer tool calls and slightly fewer tokens.

## Per-arm summary

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 8/44 | 18.2% | 54696 | 0.00 | 0 |
| web | 39/40 | 97.5% | 67933 | 5.45 | 13237 |
| snotra | 43/44 | 97.7% | 66980 | 3.42 | 12284 |

Denominators: `none` and `snotra` 12 cells and 44 criteria; `web` 11 cells and 40 criteria (T05 excluded). No token or tool-call value was `n/a`. On the 11 tasks that all three arms completed, `snotra` met 39/40 with a mean of 67010 tokens and 3.45 tool calls.

## Per-task results

| Task | Kind | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| T01 | terp | 0/3, 53435, 0 | 3/3, 65498, 5 | 3/3, 67056, 3 |
| T02 | both | 1/3, 55377, 0 | 3/3, 65886, 4 | 3/3, 67186, 4 |
| T03 | terp | 0/4, 56767, 0 | 3/4, 71861, 11 | 4/4, 66015, 3 |
| T04 | both | 2/4, 53796, 0 | 4/4, 68487, 6 (repeat) | 4/4, 66374, 5 |
| T05 | both | 0/4, 55445, 0 | excluded (arm violation) | 4/4, 66642, 3 |
| T06 | terp | 0/3, 53129, 0 | 3/3, 66686, 5 | 3/3, 65971, 4 |
| T07 | terp | 0/3, 54077, 0 | 3/3, 67912, 7 (repeat) | 3/3, 65342, 3 |
| T08 | terp | 0/4, 54408, 0 | 4/4, 68318, 6 | 4/4, 65615, 2 |
| T09 | anvil | 0/4, 54093, 0 | 4/4, 66800, 4 | 4/4, 66692, 3 |
| T10 | anvil | 1/4, 55670, 0 | 4/4, 67251, 3 | 4/4, 67652, 2 |
| T11 | anvil | 3/4, 55847, 0 | 4/4, 69905, 5 | 4/4, 66442, 2 |
| T12 | anvil | 1/4, 54309, 0 | 4/4, 68655, 4 | 3/4, 72770, 7 |

## Discarded and excluded cells

| Task | Arm | Reason | Action |
|------|-----|--------|--------|
| T04 | web | arm violation: `mcp__claude-artifacts__guide` | repeated once; the repeat was compliant and is the recorded cell |
| T07 | web | tool-call count mismatch: harness 5, list 4; the extra call could not be identified | treated as a violation, repeated once; the repeat was compliant and is the recorded cell |
| T05 | web | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once |
| T05 | web (repeat) | arm violation: `mcp__claude-artifacts__list_types` | excluded (arm violation) |

No tool-call count mismatch in the recorded cells. No reply-format problems. The web subjects that listed a `ToolSearch select:WebFetch` call used the allowed loading call; it is counted in their tool calls.

Blinding note: the grader saw neither arm nor tool calls, but several answers name their own source in the text ("no tools were allowed", "read through a summarizing fetch", "source: anvil page ..."), so the arm could be guessed from some answers.

Plan integrity: `benchmark/BENCHMARK-PLAN.md` is unchanged from the start of the run (SHA-1 `97cb7cc09b11e6469aabbc7623cba1ebc46c4a91`).

## Appendix: grader output

Grades per criterion after mapping the opaque ids back to arms. The rubrics are those of the plan.

### T01

| Arm | 1 | 2 | 3 |
|-----|---|---|---|
| none | not met: plain Akka `Backoff.OnFailure`, not the library helper | not met: declines to state the defaults | not met: does not state 0.2 |
| web | met: `.BackoffOnFailure("gateway")` | met: 3 s and 30 s | met: 0.2 |
| snotra | met: `BackoffOnFailure("gateway")` | met: 3 s and 30 s | met: 0.2 |

### T02

| Arm | 1 | 2 | 3 |
|-----|---|---|---|
| none | not met: `BackoffOpts.OnStopSupervisor`, flagged as unverified | not met: stop-intent flag, no `WithFinalStopMessage` | met: child name passed |
| web | met: `BackoffOnStop` | met: `WithFinalStopMessage(msg => msg is Shutdown)` | met: `childName: "download-manager"` |
| snotra | met: `BackoffOnStop`, explicitly not `BackoffOnFailure` | met: `WithFinalStopMessage(msg => msg is Shutdown)` | met: `childName: "download-manager"` |

### T03

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: `IHealthCheck` | not met: `AddHealthChecks` | not met: fixed 2 s probe period | not met: 5 s per check |
| web | not met: passes a delegate, does not implement `IStartupGate` | met: `AddStartupGate("mydb", ...)` | met: 1, 2, 4, 8, 16, 30 s | met: 10 s |
| snotra | met: `IStartupGate` with `Task<bool> CheckAsync(CancellationToken)` | met: `AddStartupGate<DatabaseGate>()` | met: 1, 2, 4, 8, 16, 30 s | met: 10 s |

### T04

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | met: implements `IValidateOptions<FeedOptions>` | not met: `List<string>`, not `ValidationFailures` | not met: `failures.Add` and `ValidateOptionsResult.Fail` | met: `AddOptions` plus `ValidateOnStart()` and validator registration |
| web (repeat) | met | met: `new ValidationFailures(FeedOptions.SectionName)` | met: `Require` and `ToResult()` | met: `AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>()` |
| snotra | met | met: `new ValidationFailures(FeedOptions.SectionName)` | met: `Require` and `ToResult()` | met: `AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>()` |

### T05

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: hand-written `OrderDirectory` | not met: `SetReceiveTimeout` and a manual count | not met: `OrderEnvelope` with `OrderId` | not met: `Context.Stop(Self)` |
| web | excluded | excluded | excluded | excluded |
| snotra | met: `WithEntityRegion<OrderActor>(resolver => ...)` | met: `with { PassivationTimeout = 5 min, MaxEntities = 500 }` | met: `PlaceOrder(string EntityId, ...) : IWithEntityId` | met: `Context.Parent.Tell(Passivate.Instance)` |

### T06

| Arm | 1 | 2 | 3 |
|-----|---|---|---|
| none | not met: `ActorRegistry.TryGet<OrderManager>` | not met: `Context.Child` plus `Tell` with `Sender` | not met: `IsNobody()` check |
| web | met: `TryGetActor<OrderManager>(out ...)` | met: `ChildForward("worker", m)` | met: `NotFound` when it returns `false` |
| snotra | met: `TryGetActor<OrderManager>(out ...)` | met: `ChildForward("worker", m)` | met: `NotFound` when it returns `false` |

### T07

| Arm | 1 | 2 | 3 |
|-----|---|---|---|
| none | not met: `AddAkka` extension method | not met: letters, digits and hyphens only, hedged | not met: hedged, type unconfirmed |
| web (repeat) | met: `ActorSystemSetup`, `ActorSystemName`, `BuildSystem` | met: letters, digits, `-`, `_`, starts with letter or digit (ASCII not explicit) | met: `InvalidOperationException` |
| snotra | met: `ActorSystemSetup`, `ActorSystemName`, `BuildSystem` | met: ASCII letters, digits, `-`, `_`, starts with ASCII letter or digit | met: `InvalidOperationException` |

### T08

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: hand-rolled policy | not met: `GetDelay` | not met: seeded `Random` in a custom class | not met: 0.5 to 1.0 |
| web | met: `Backoff.Create` 200 ms, 2, 10 s | met: `DelayWithJitter(attempt)` | met: `random: new Random(42)` | met: 0.75 to 1.25, capped |
| snotra | met: `Backoff.Create` 200 ms, 2, 10 s | met: `DelayWithJitter(attempt)` through a wrapper | met: seeded `Random` passed as `random:` | met: 0.75 to 1.25, capped |

### T09

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: `PauseDownloadResult` / `PauseDownloadSucceeded` | not met: `GetPlaylistDetail` | not met: `DownloadPaused` | not met: allows sharing a generic error type |
| web | met | met | met: `PersistedDownloadPaused` | met: own hierarchy, no `IDownloadResponse`, one file |
| snotra | met | met | met: `PersistedDownloadPaused` | met: own hierarchy, no `IDownloadResponse`, one file |

### T10

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: public class with `IMeterFactory` | not met: no `_total` / `_seconds`, unit `ms` | met: `AddMeter(SearchMetrics.MeterName)` (loose match through the constant) | not met: tags with `search.text`, only warns |
| web | met: `internal static readonly Meter` named `Acme.Search` | met: `requests_total`, `duration_seconds`, `"s"` | met: `AddMeter("Acme.Search")` | met: bounded `reason` tag, free text rejected |
| snotra | met: `internal static readonly Meter` named `Acme.Search` | met: `requests_total`, `duration_seconds`, `"s"` | met: `AddMeter("Acme.Search")` | met: bounded `reason` tag, query strings never tags |

### T11

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | met: `ILoggingAdapter` | met: `FetchFailed` handler | met: `Error(ex, "... {Url}", url)` | not met: logger captured in a `Select` lambda |
| web | met | met | met | met: `.Log("fetched-item")` |
| snotra | met | met | met | met: `.Log("fetched-item")` |

### T12

| Arm | 1 | 2 | 3 | 4 |
|-----|---|---|---|---|
| none | not met: `OrderActor` | met: `WithShardRegion` with `PassivateIdleEntityAfter` 5 min | not met: offers `SetReceiveTimeout` as an alternative | not met: wraps in `BackoffOnRestartSupervisor` |
| web | met: `OrderWorker` | met | met: says not to use `SetReceiveTimeout` | met: not wrapped, region recreates the entity on the next message |
| snotra | met: `OrderWorker` | met | met: says not to use `SetReceiveTimeout` | not met: proposes wrapping with `BackoffOnFailure`, never says the region recreates the entity |
