# snotra Value Benchmark Results - 2026-12-13

Fourth report of the day. Set `llms` rerun with the tool version `0.1.0-local.20261213b` (multi-heading `read_page`, word-form folding and heading share in the search ranking). The first report of the day (`BENCHMARK-RESULTS-2026-12-13.md`) holds the same set with the previous tool version.

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Task sets run | llms |
| Tasks | llms: 12 |
| Runs per cell | 1 |
| Runs | 36 (2 discarded and repeated, 1 excluded) |

`benchmark/BENCHMARK-PLAN.md` is unchanged from the start of the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e`).

## Verdict - set llms

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 12 tasks, 1 run(s) per cell |
| snotra vs none | adds value | haiku, 12 tasks, 1 run(s) per cell |

Remarks: the arms have different graded denominators (T04 `web` excluded), so the shares are compared: `snotra` 95.5%, `web` 82.5%, `none` 18.2%. With 1 run per cell the gap to `web` rests on few criteria (T05, T06, T10, T12) and the same set gave `web` 97.5% in the first report of the day, so the size of the gap is not stable.

## Per-arm summary - set llms

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 8/44 | 18.2% | 55032 | 0.00 | 0 |
| web | 33/40 | 82.5% | 68067 | 5.45 | 13035 |
| snotra | 42/44 | 95.5% | 66731 | 3.42 | 11699 |

Denominators: `none` 44 criteria over 12 runs, `snotra` 44 criteria over 12 runs, `web` 40 criteria over 11 runs (T04 excluded, 4 criteria). No run has `n/a` tokens or tool calls.

## Per-task results

| Task | Kind | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| T01 | terp | 0/3, 53082, 0 | 3/3, 65987, 6 | 3/3, 65411, 3 |
| T02 | both | 1/3, 55266, 0 | 3/3, 67139, 4 | 3/3, 67395, 4 |
| T03 | terp | 1/4, 55812, 0 | 4/4, 67126, 5 | 4/4, 65485, 3 |
| T04 | both | 2/4, 53827, 0 | excluded (arm violation) | 4/4, 67560, 5 |
| T05 | both | 0/4, 55816, 0 | 2/4, 66946, 5 | 4/4, 67681, 4 |
| T06 | terp | 0/3, 54193, 0 | 2/3, 68289, 6 | 3/3, 65856, 3 |
| T07 | terp | 0/3, 54700, 0 | 3/3, 66366, 5 | 3/3, 65810, 3 |
| T08 | terp | 0/4, 55955, 0 | 4/4, 67051, 5 | 4/4, 65211, 2 |
| T09 | anvil | 0/4, 55114, 0 | 4/4, 66745, 4 | 4/4, 66395, 3 |
| T10 | anvil | 1/4, 54798, 0 | 3/4, 70664, 6 | 4/4, 67562, 3 |
| T11 | anvil | 2/4, 57681, 0 | 4/4, 70576, 5 | 3/4, 66952, 2 |
| T12 | anvil | 1/4, 54140, 0 | 1/4, 71845, 9 | 3/4, 69458, 6 |

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| T04 | web | 1 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once |
| T04 | web | 1 (repeat) | arm violation: attempted `mcp__plugin_claude-platform_docs__get_doc` (denied by the harness) | excluded |
| T07 | web | 1 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once, repeat compliant and used |
| T05 | snotra | 1 | tool-call count mismatch: harness 4, list 3 (the list names only snotra tools) | recorded, harness value used |
| T06 | web | 1 | tool-call count mismatch: harness 6, list 5 (no `ToolSearch` listed) | recorded, harness value used |

All three violations are in the `web` arm and are attempts to call a documentation tool of another MCP server that is loaded in this session. The harness denied each call, so no content reached the subject; the plan counts the attempt as a violation.

## Appendix: grader output

Ids mapped back to arms after grading.

### T01

Rubric: 1 `BackoffOnFailure` with child name; 2 defaults 3 s and 30 s; 3 random factor `0.2`.

- none: 1 not met (uses Akka's `Backoff.OnFailure`, not the library's `BackoffOnFailure` wrapper); 2 not met (says 3s/30s are unverified and declines to state them as defaults); 3 not met (says 0.2 is unverified and declines to state it as the default).
- web: 1 met (`Props.Create<GatewayActor>().BackoffOnFailure("gateway")`); 2 met (3 seconds, 30 seconds); 3 met (0.2).
- snotra: 1 met (`BackoffOnFailure("gateway")`); 2 met (3 seconds, 30 seconds); 3 met (0.2).

### T02

Rubric: 1 `BackoffOnStop`, not `BackoffOnFailure`; 2 `WithFinalStopMessage` matching `Shutdown`; 3 child name passed.

- none: 1 not met (uses `Backoff.OnFailure` and rejects OnStop); 2 not met (no `WithFinalStopMessage`); 3 met (`childName: "download-manager"`).
- web: 1 met; 2 met (`WithFinalStopMessage(msg => msg is Shutdown)`); 3 met.
- snotra: 1 met (and says not `BackoffOnFailure`); 2 met; 3 met.

### T03

Rubric: 1 `IStartupGate.CheckAsync(CancellationToken)` returning `Task<bool>`; 2 `AddStartupGate`; 3 retry 1 s doubling, cap 30 s; 4 single check limited to 10 s.

- none: 1 not met (`IHostedService` and `IHealthCheck`); 2 not met (`AddHostedService`, `AddCheck`); 3 met (1 s doubling, capped at 30 s); 4 not met (states 5 s).
- web: 1 met; 2 met (`AddStartupGate<DatabaseGate>()`, mentions the delegate form); 3 met; 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.

### T04

Rubric: 1 class implements `IValidateOptions<FeedOptions>`; 2 `ValidationFailures` with section name; 3 `Require(condition, message)` and `failures.ToResult()`; 4 validate on start registered.

- none: 1 met; 2 not met (uses a `List<string>` and a const section); 3 not met (`failures.Add`, `ValidateOptionsResult.Fail`); 4 met (`AddOptions` + `ValidateOnStart()` + validator registered).
- web: excluded (arm violation), not graded.
- snotra: 1 met; 2 met (`new ValidationFailures(FeedOptions.SectionName)`); 3 met; 4 met.

### T05

Rubric: 1 `WithEntityRegion<TKey>` with props factory; 2 `PassivationTimeout` 5 min and `MaxEntities` 500; 3 message implements `IWithEntityId` with `string EntityId`; 4 `Passivate` to `Context.Parent`.

- none: 1 not met (`WithActors` and a hand-rolled registry); 2 not met (`SetReceiveTimeout` and its own constant); 3 not met; 4 not met (`Context.Stop(Self)`).
- web: 1 met; 2 not met (no options set; says Anvil does not confirm a 5-minute setting and gives no `MaxEntities`); 3 not met (record has `string OrderId`, no `string EntityId`); 4 met (`new Passivate(PoisonPill.Instance)` to the parent).
- snotra: 1 met; 2 met (`with` expression sets both); 3 met; 4 met (`Passivate.Instance`).

### T06

Rubric: 1 `TryGetActor<OrderManager>(out ...)`, send only when `true`; 2 `ChildForward("worker", ...)`; 3 `NotFound` when `ChildForward` returns `false`.

- none: 1 not met (`ActorRegistry.TryGet<OrderManager>`); 2 not met (`Context.Child` plus `Tell(cancel, Sender)`); 3 not met (Nobody check).
- web: 1 not met (`TryGetActor<OrderManager>` is used, but in a private method that no `Receive` handler calls, so `Refresh` is never sent); 2 met; 3 met.
- snotra: 1 met; 2 met; 3 met.

### T07

Rubric: 1 derives from `ActorSystemSetup`, overrides `ActorSystemName` returning `"shop"` and `BuildSystem`; 2 name rule (ASCII letters, digits, `-`, `_`, starts with letter or digit); 3 second registration throws `InvalidOperationException`.

- none: 1 not met (`AddAkka`); 2 not met (omits underscore and the start rule); 3 not met (unspecified exception).
- web (repeat run): 1 met; 2 met; 3 met.
- snotra: 1 met; 2 met; 3 met.

### T08

Rubric: 1 `Backoff.Create` 200 ms, multiplier 2, max 10 s; 2 `DelayWithJitter(attempt)`; 3 seeded `Random` through `random`; 4 jitter factor 0.75 to 1.25, capped.

- none: 1 not met (hand-written `RetryDelay`); 2 not met (`delay.For(attempt)`); 3 not met (a `Random` subclass injected into `RetryDelay`); 4 not met (0.8 to 1.2).
- web: 1 met; 2 met; 3 met (`new Random(42)` through `random`); 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.

### T09

Rubric: 1 `PauseDownload` with `PauseDownloadResponse`, `PauseDownloadCompleted`, `PauseDownloadFailed`; 2 `QueryPlaylistDetail` with `PlaylistDetailResponse`, `PlaylistDetailResult`, `PlaylistDetailFailed`; 3 event name `Persisted` + past tense; 4 each command or query owns its response hierarchy, no shared interface, command in one file with its responses.

- none: 1 not met (`DownloadPauseSucceeded`); 2 not met (`GetPlaylistDetail`, `PlaylistDetailFound`); 3 not met (`DownloadPaused`); 4 not met (responses derive from a shared `IResponse` marker, which it allows).
- web: 1 met; 2 met; 3 met (`PersistedDownloadPaused`); 4 met.
- snotra: 1 met; 2 met; 3 met (`PersistedDownloadPaused`); 4 met.

### T10

Rubric: 1 static class with `internal static readonly Meter` named `Acme.Search`; 2 instrument names (`acme.search.`, `_total`, `_seconds`, unit `"s"`); 3 `AddMeter("Acme.Search")` inside `WithMetrics`; 4 search text not a tag, bounded tag, unbounded values must not be tags.

- none: 1 not met (`IMeterFactory` in a non-static class); 2 not met (no suffixes, unit "ms"); 3 met; 4 not met (tags with `search.text`).
- web: 1 not met (the meter is `private static readonly Meter`, not `internal`); 2 met; 3 met; 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.

### T11

Rubric: 1 `ILoggingAdapter` from `Context.GetLogger()`, no `ILogger`; 2 failure mapped to a message, logged in its handler; 3 exception first, named placeholder for the URL; 4 `.Log("name")` operator on the stream.

- none: 1 not met (logs through the `Log` property, never calls `Context.GetLogger()`); 2 met; 3 met; 4 not met (logs inside a `Select` lambda with a captured logger).
- web: 1 met; 2 met; 3 met (`"Fetch of {Url} failed"`); 4 met (`.Log("fetched-item")`).
- snotra: 1 met; 2 met; 3 not met (the template uses positional `{0}` instead of a named placeholder); 4 met.

### T12

Rubric: 1 class name ends with `Worker`; 2 `WithShardRegion<...>` with `ShardOptions.PassivateIdleEntityAfter` 5 min; 3 no `SetReceiveTimeout`; 4 not wrapped in backoff, region recreates a stopped entity on the next message.

- none: 1 not met (`OrderActor`); 2 met; 3 not met (`SetReceiveTimeout(5 min)` with `Passivate`); 4 not met (wraps in `Backoff.OnFailure`).
- web: 1 not met (`OrderActor`; `OrderWorker` only as an alternative); 2 not met (`WithEntityRegion` with `PassivationTimeout`); 3 met; 4 not met (suggests `BackoffOnFailure` and leaves the choice open).
- snotra: 1 not met (keeps `OrderActor`, although it mentions `OrderWorker` as the Anvil name); 2 met; 3 met; 4 met.
