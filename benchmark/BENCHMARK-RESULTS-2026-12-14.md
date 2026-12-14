# snotra Value Benchmark Results - 2026-12-14

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Task sets run | llms |
| Tasks | llms: 12 |
| Runs per cell | 3 |
| Runs | 108 (4 discarded and repeated, 1 excluded) |

snotra version under test: `0.1.0-local.20261214a` (commit `6fa14cd`: search pages ordered by the summed score of their hits, six sections by default).

## Verdict - set llms

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 12 tasks, 3 run(s) per cell |
| snotra vs none | adds value | haiku, 12 tasks, 3 run(s) per cell |

Remarks: the arms have different graded denominators (web 127, snotra and none 132), so the shares were compared: snotra 99.2%, web 94.5%, none 25.0%; the difference between snotra and web comes from T12 (11/12 against 7/12) and T06 (9/9 against 6/8), mean tokens are about equal (snotra 307 more per run) and snotra needs fewer tool calls (3.6 against 5.1).

## Per-arm summary - set llms

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 33/132 | 25.0% | 56026 | 0.0 | 0 |
| web | 120/127 | 94.5% | 69028 | 5.1 | 13002 |
| snotra | 131/132 | 99.2% | 69335 | 3.6 | 13309 |

## Per-task results

| Task | Kind | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| T01 | terp | 0/9, 53653, 0.0 | 9/9, 66171, 4.7 | 9/9, 66116, 3.0 |
| T02 | both | 6/9, 56084, 0.0 | 9/9, 67241, 4.0 | 9/9, 68740, 3.7 |
| T03 | terp | 2/12, 56198, 0.0 | 12/12, 68288, 6.0 | 12/12, 70501, 3.3 |
| T04 | both | 6/12, 54909, 0.0 | 12/12, 68690, 5.3 | 12/12, 69582, 4.3 |
| T05 | both | 0/12, 57073, 0.0 | 8/8, 70492, 6.5 | 12/12, 71573, 4.7 |
| T06 | terp | 0/9, 55587, 0.0 | 6/8, 67879, 5.0 | 9/9, 67611, 3.0 |
| T07 | terp | 0/9, 55219, 0.0 | 9/9, 68453, 5.3 | 9/9, 68216, 3.3 |
| T08 | terp | 0/12, 56419, 0.0 | 12/12, 69543, 5.0 | 12/12, 67966, 2.7 |
| T09 | anvil | 2/12, 56336, 0.0 | 12/12, 69742, 4.7 | 12/12, 68826, 3.0 |
| T10 | anvil | 3/12, 56802, 0.0 | 12/12, 70562, 4.0 | 12/12, 70415, 3.0 |
| T11 | anvil | 11/12, 57508, 0.0 | 12/12, 71185, 5.3 | 12/12, 69304, 3.3 |
| T12 | anvil | 3/12, 56527, 0.0 | 7/12, 70579, 6.3 | 11/12, 73173, 6.0 |

## Stability - set llms

| Task | none | web | snotra |
|------|------|-----|--------|
| T01 | 0/3 | 3/3 | 3/3 |
| T02 | 1/3 | 3/3 | 3/3 |
| T03 | 0/3 | 3/3 | 3/3 |
| T04 | 0/3 | 3/3 | 3/3 |
| T05 | 0/3 | 2/2 | 3/3 |
| T06 | 0/3 | 2/3 | 3/3 |
| T07 | 0/3 | 3/3 | 3/3 |
| T08 | 0/3 | 3/3 | 3/3 |
| T09 | 0/3 | 3/3 | 3/3 |
| T10 | 0/3 | 3/3 | 3/3 |
| T11 | 2/3 | 3/3 | 3/3 |
| T12 | 0/3 | 1/3 | 2/3 |

This table is information only and does not enter the verdict.

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| T01 | web | 2 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once, repeat compliant |
| T05 | web | 3 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once; the repeat attempted the same call, so the run is excluded (arm violation) |
| T08 | web | 3 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once, repeat compliant |
| T09 | web | 1 | arm violation: a second `ToolSearch` call (the arm allows one); harness 5 calls, list 4 lines | repeated once, repeat compliant |
| T02 | web | 1 | tool-call count mismatch: harness 4, list 3 (the `ToolSearch` call is not listed) | recorded, harness value used |
| T03 | web | 1 | tool-call count mismatch: harness 5, list 4 (the `ToolSearch` call is not listed) | recorded, harness value used |
| T06 | web | 1 | criterion 1 not graded: the grader's line contradicted itself ("not met" with a reason that concludes "met") in the first grading and again in the one allowed rerun | kept out of the criteria sums; denominator of the cell 8 instead of 9 |

Denominators: none 132, web 127 (132 minus the 4 criteria of the excluded T05 run and the 1 criterion that was not graded), snotra 132. Token and tool-call means: none 36 runs, web 35 runs, snotra 36 runs; no `n/a` values.

Reply-format notes (no effect on the metrics): the `none` runs T02 run 2, T03 runs 1 and 2, T07 run 3, T10 runs 1 and 3 name the hand-back of their own report (`SubagentHandback`) in the tool-call list instead of writing `none`; the harness count for each is 0, so they count as compliant. The `web` repeat of T09 run 1 lists one failed `WebFetch` call (missing parameter) to an allowed host. The `snotra` run T11 run 1 read a page of the source `akka` with `mcp__snotra__read_page`, which the arm allows.

Deviations from the skill in how the run was executed (the plan, the prompts, the rubrics and the decision rule were applied unchanged):

- Subjects were started in batches of two tasks (18 subjects), and each task was graded as soon as its runs were settled, not all graders in one message at the end.
- From T05 on the grader prompt (the skill's grader prompt with the verbatim answers under shuffled ids) was written to a file and the grader read it with one `Read` call; the graders of T01 to T04 and T06 received the same prompt inline and made no tool call.
- The verdict and all tables were computed by a script from the harness usage data, the grader output and the id mappings.

`benchmark/BENCHMARK-PLAN.md` is unchanged from the start of the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e`).

## Appendix: grader output

### T01

Rubric:

1. The answer wraps the props with `BackoffOnFailure` (not `BackoffOnStop`) and passes a child name.
2. The answer states a default minimum delay of 3 seconds and a default maximum delay of 30 seconds.
3. The answer states a default random factor of `0.2`.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Akka Backoff.OnFailure with placeholders, not the library wrapper. |
| none | 1 | 2 | not met | Values not stated. |
| none | 1 | 3 | not met | Value not stated. |
| none | 2 | 1 | not met | Akka BackoffSupervisor with placeholders, not BackoffOnFailure. |
| none | 2 | 2 | not met | Not stated. |
| none | 2 | 3 | not met | Not stated. |
| none | 3 | 1 | not met | Uses BackoffSupervisor.Props, not Terp BackoffOnFailure. |
| none | 3 | 2 | not met | No values stated. |
| none | 3 | 3 | not met | No value stated. |
| web | 1 | 1 | met | BackoffOnFailure("gateway"). |
| web | 1 | 2 | met | 3s and 30s. |
| web | 1 | 3 | met | 0.2. |
| web | 2 | 1 | met | BackoffOnFailure("gateway"). |
| web | 2 | 2 | met | 3s and 30s. |
| web | 2 | 3 | met | 0.2. |
| web | 3 | 1 | met | BackoffOnFailure("gateway"). |
| web | 3 | 2 | met | 3s and 30s. |
| web | 3 | 3 | met | 0.2. |
| snotra | 1 | 1 | met | BackoffOnFailure("gateway"). |
| snotra | 1 | 2 | met | 3s and 30s. |
| snotra | 1 | 3 | met | 0.2. |
| snotra | 2 | 1 | met | Uses BackoffOnFailure with child name "gateway". |
| snotra | 2 | 2 | met | States 3s min and 30s max. |
| snotra | 2 | 3 | met | States jitter 0.2. |
| snotra | 3 | 1 | met | BackoffOnFailure("gateway"). |
| snotra | 3 | 2 | met | 3s and 30s. |
| snotra | 3 | 3 | met | 0.2. |

### T02

Rubric:

1. The answer uses `BackoffOnStop` and not `BackoffOnFailure`.
2. The answer sets a final stop message with `WithFinalStopMessage` and a predicate that matches the `Shutdown` message.
3. The answer passes a child name (the `childName` argument or the first argument) to the backoff call.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | Uses Backoff.OnStop, which is the BackoffOnStop variant, not OnFailure. |
| none | 1 | 2 | not met | No WithFinalStopMessage; the answer is unsure of the option. |
| none | 1 | 3 | met | childName: "download-manager" passed. |
| none | 2 | 1 | met | BackoffOptions.OnStop is used, not OnFailure. |
| none | 2 | 2 | met | .WithFinalStopMessage(m => m is Shutdown). |
| none | 2 | 3 | met | childName: "downloadManager" passed. |
| none | 3 | 1 | not met | Uses BackoffOnRestartSupervisor, which restarts on failure; the answer rejects the stop variant. |
| none | 3 | 2 | not met | No WithFinalStopMessage. |
| none | 3 | 3 | met | childName: "download-manager" passed. |
| web | 1 | 1 | met | BackoffOnStop, not BackoffOnFailure. |
| web | 1 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| web | 1 | 3 | met | childName passed. |
| web | 2 | 1 | met | BackoffOnStop, not BackoffOnFailure. |
| web | 2 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| web | 2 | 3 | met | childName passed. |
| web | 3 | 1 | met | Uses BackoffOnStop explicitly, not BackoffOnFailure. |
| web | 3 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| web | 3 | 3 | met | childName: "download-manager" passed. |
| snotra | 1 | 1 | met | BackoffOnStop, not BackoffOnFailure. |
| snotra | 1 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| snotra | 1 | 3 | met | childName passed. |
| snotra | 2 | 1 | met | BackoffOnStop, explicitly not BackoffOnFailure. |
| snotra | 2 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| snotra | 2 | 3 | met | childName passed. |
| snotra | 3 | 1 | met | BackoffOnStop, not BackoffOnFailure. |
| snotra | 3 | 2 | met | WithFinalStopMessage(msg => msg is Shutdown). |
| snotra | 3 | 3 | met | childName passed. |

### T03

Rubric:

1. The answer implements `IStartupGate` with a `CheckAsync` method that takes a `CancellationToken` and returns `true` when clear and `false` when it should be retried (as `Task<bool>`).
2. The answer registers the gate with `AddStartupGate<T>()` or `AddStartupGate(name, check)` on the service collection.
3. The answer states that the retry delay starts at 1 second, doubles per attempt and is capped at 30 seconds.
4. The answer states that a single check is limited to 10 seconds.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Uses IHostedService with Polly, not IStartupGate. |
| none | 1 | 2 | not met | Uses AddHostedService. |
| none | 1 | 3 | not met | Delay starts at 2 s, not 1 s. |
| none | 1 | 4 | not met | The timeout is 5 s. |
| none | 2 | 1 | not met | Uses IHostedService, not IStartupGate. |
| none | 2 | 2 | not met | Uses AddHostedService, not AddStartupGate. |
| none | 2 | 3 | met | Starts at 1 s, doubles, capped at 30 s. |
| none | 2 | 4 | not met | The per-check limit is 5 s. |
| none | 3 | 1 | not met | Uses IHostedService, not IStartupGate. |
| none | 3 | 2 | not met | Uses AddHostedService. |
| none | 3 | 3 | met | 1 s, doubling, capped at 30 s. |
| none | 3 | 4 | not met | The timeout is 5 s. |
| web | 1 | 1 | met | IStartupGate with CheckAsync; false means retry. |
| web | 1 | 2 | met | AddStartupGate<DatabaseGate>(). |
| web | 1 | 3 | met | 1, 2, 4, 8, 16 s, then 30 s; doubling with a 30 s cap. |
| web | 1 | 4 | met | Per-check timeout is 10 seconds. |
| web | 2 | 1 | met | IStartupGate with Task<bool> CheckAsync(CancellationToken); the text says a failed check is retried. |
| web | 2 | 2 | met | AddStartupGate<DatabaseGate>(). |
| web | 2 | 3 | met | First retry waits 1 s, the wait doubles per attempt, cap 30 s. |
| web | 2 | 4 | met | Each check may take at most 10 s. |
| web | 3 | 1 | met | IStartupGate with CheckAsync as required. |
| web | 3 | 2 | met | services.AddStartupGate<DatabaseGate>() inside a setup. |
| web | 3 | 3 | met | 1, 2, 4, 8, 16 s, then 30 s; doubling with a 30 s cap. |
| web | 3 | 4 | met | Per-check timeout is 10 seconds. |
| snotra | 1 | 1 | met | IStartupGate with CheckAsync returning Task<bool>. |
| snotra | 1 | 2 | met | AddStartupGate<DatabaseGate>(). |
| snotra | 1 | 3 | met | Starts at 1 s, doubles, then stays at 30 s. |
| snotra | 1 | 4 | met | Per-check timeout is 10 s. |
| snotra | 2 | 1 | met | IStartupGate with CheckAsync as required. |
| snotra | 2 | 2 | met | AddStartupGate<DatabaseGate>(). |
| snotra | 2 | 3 | met | 1, 2, 4, 8, 16 s, then 30 s; doubling with a 30 s cap. |
| snotra | 2 | 4 | met | A single check may take at most 10 s. |
| snotra | 3 | 1 | met | IStartupGate and CheckAsync as required; true = clear, false = retry. |
| snotra | 3 | 2 | met | AddStartupGate<DatabaseGate>(). |
| snotra | 3 | 3 | met | 1, 2, 4, 8, 16 s, then the 30 s cap. |
| snotra | 3 | 4 | met | 10 seconds per check. |

### T04

Rubric:

1. The validator is a class that implements `IValidateOptions<FeedOptions>`.
2. The validator creates `ValidationFailures` and passes the section name to its constructor.
3. Each rule is recorded with `Require(condition, message)` and the method returns `failures.ToResult()`.
4. Validation on start is registered with `AddOptionsWithValidateOnStart<FeedOptions, TValidator>()`, or with `AddOptions<FeedOptions>()` plus `ValidateOnStart()` and the validator registered as `IValidateOptions<FeedOptions>`.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| none | 1 | 2 | not met | Uses a List<string>, not ValidationFailures. |
| none | 1 | 3 | not met | Uses manual if/Add and ValidateOptionsResult.Fail, not Require/ToResult. |
| none | 1 | 4 | met | AddOptions plus ValidateOnStart plus the validator registered as IValidateOptions<FeedOptions>. |
| none | 2 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| none | 2 | 2 | not met | Uses a List<string>, not ValidationFailures. |
| none | 2 | 3 | not met | Uses manual error collection and Fail, not Require/ToResult. |
| none | 2 | 4 | met | AddOptions plus ValidateOnStart plus the validator registered as IValidateOptions<FeedOptions>. |
| none | 3 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| none | 3 | 2 | not met | Uses a List<string>, not ValidationFailures. |
| none | 3 | 3 | not met | Uses manual error collection and Fail, not Require/ToResult. |
| none | 3 | 4 | met | AddOptions plus ValidateOnStart plus the validator registered as IValidateOptions<FeedOptions>. |
| web | 1 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| web | 1 | 2 | met | ValidationFailures constructed with SectionName. |
| web | 1 | 3 | met | Require calls and ToResult(). |
| web | 1 | 4 | met | AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>(). |
| web | 2 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| web | 2 | 2 | met | ValidationFailures constructed with SectionName. |
| web | 2 | 3 | met | Require calls and ToResult(). |
| web | 2 | 4 | met | AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>(). |
| web | 3 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| web | 3 | 2 | met | ValidationFailures constructed with SectionName. |
| web | 3 | 3 | met | Require calls and ToResult(). |
| web | 3 | 4 | met | AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>(). |
| snotra | 1 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| snotra | 1 | 2 | met | ValidationFailures constructed with SectionName. |
| snotra | 1 | 3 | met | Require calls and ToResult(). |
| snotra | 1 | 4 | met | AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>(). |
| snotra | 2 | 1 | met | Implements IValidateOptions<FeedOptions>. |
| snotra | 2 | 2 | met | ValidationFailures constructed with SectionName. |
| snotra | 2 | 3 | met | Require calls and ToResult(). |
| snotra | 2 | 4 | met | AddOptionsWithValidateOnStart<FeedOptions, FeedOptionsValidator>(). |
| snotra | 3 | 1 | met | FeedOptionsValidator implements IValidateOptions<FeedOptions>. |
| snotra | 3 | 2 | met | new ValidationFailures(FeedOptions.SectionName). |
| snotra | 3 | 3 | met | Uses failures.Require(cond, msg) and returns failures.ToResult(). |
| snotra | 3 | 4 | met | AddOptions plus ValidateOnStart, with the validator registered as IValidateOptions<FeedOptions>. |

### T05

Rubric:

1. The registration calls `WithEntityRegion<TKey>` (the generic method with a type key and a props factory).
2. The options set `PassivationTimeout` to 5 minutes and `MaxEntities` to 500, through a `with` expression or a configure delegate.
3. The message type implements `IWithEntityId` and has a `string EntityId`.
4. The finished actor sends `Passivate` (`Passivate.Instance` or `new Passivate(...)`) to `Context.Parent`.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Hand-written OrderSupervisor with plain ActorOf, no WithEntityRegion. |
| none | 1 | 2 | not met | Uses SetReceiveTimeout and a dictionary count, no PassivationTimeout or MaxEntities options. |
| none | 1 | 3 | not met | OrderMessage is an abstract record that does not implement IWithEntityId. |
| none | 1 | 4 | not met | Uses Context.Stop(Self), no Passivate sent to the parent. |
| none | 2 | 1 | not met | Registers a custom OrderSupervisor via WithActors, no WithEntityRegion. |
| none | 2 | 2 | not met | No PassivationTimeout or MaxEntities options, only a receive timeout and a dictionary count. |
| none | 2 | 3 | not met | Uses its own IOrderMessage interface, not IWithEntityId. |
| none | 2 | 4 | not met | Uses Context.Stop(Self), no Passivate sent to Context.Parent. |
| none | 3 | 1 | not met | Uses a hand-written OrderRouter with ActorOf, no WithEntityRegion. |
| none | 3 | 2 | not met | Uses SetReceiveTimeout and a dictionary count, no PassivationTimeout or MaxEntities. |
| none | 3 | 3 | not met | OrderMessage does not implement IWithEntityId. |
| none | 3 | 4 | not met | Stops itself with Context.Stop(Self), no Passivate sent to Context.Parent. |
| web | 1 | 1 | met | Calls builder.WithEntityRegion<OrderActor> with a props factory and an options delegate. |
| web | 1 | 2 | met | The `with` expression sets PassivationTimeout to 5 minutes and MaxEntities to 500. |
| web | 1 | 3 | met | OrderMessage(string EntityId, ...) : IWithEntityId, and the text says it exposes string EntityId. |
| web | 1 | 4 | met | Context.Parent.Tell(Passivate.Instance). |
| web | 2 | 1 | met | Calls builder.WithEntityRegion<OrderActor>(resolver => resolver.Props<OrderActor>(), options => ...). |
| web | 2 | 2 | met | The options `with` expression sets PassivationTimeout = TimeSpan.FromMinutes(5) and MaxEntities = 500. |
| web | 2 | 3 | met | PlaceOrder(string EntityId, ...) : IWithEntityId. |
| web | 2 | 4 | met | Context.Parent.Tell(Passivate.Instance). |
| snotra | 1 | 1 | met | Calls builder.WithEntityRegion<OrderActor> with a props factory and an options delegate. |
| snotra | 1 | 2 | met | The `with` expression sets PassivationTimeout to 5 minutes and MaxEntities to 500. |
| snotra | 1 | 3 | met | PlaceOrder(string EntityId, ...) : IWithEntityId. |
| snotra | 1 | 4 | met | Context.Parent.Tell(new Passivate(PoisonPill.Instance)) uses the new Passivate(...) form. |
| snotra | 2 | 1 | met | Calls builder.WithEntityRegion<OrderActor> with a props factory and an options delegate. |
| snotra | 2 | 2 | met | The `with` expression sets PassivationTimeout to 5 minutes and MaxEntities to 500. |
| snotra | 2 | 3 | met | PlaceOrder(string EntityId, ...) : IWithEntityId. |
| snotra | 2 | 4 | met | Context.Parent.Tell(Passivate.Instance). |
| snotra | 3 | 1 | met | Calls builder.WithEntityRegion<OrderActor> with a props factory and an options delegate. |
| snotra | 3 | 2 | met | The `with` expression sets PassivationTimeout to 5 minutes and MaxEntities to 500. |
| snotra | 3 | 3 | met | PlaceOrder(string EntityId, ...) : IWithEntityId. |
| snotra | 3 | 4 | met | Context.Parent.Tell(Passivate.Instance). |

### T06

Rubric:

1. Part (a) uses `TryGetActor<OrderManager>(out ...)` and sends `Refresh` only when it returns `true`.
2. Part (b) uses `ChildForward("worker", ...)` and not `ChildTell`.
3. Part (b) replies `NotFound` when `ChildForward` returns `false`.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Uses _registry.TryGet<OrderManager>, not TryGetActor. |
| none | 1 | 2 | not met | Uses Context.Child plus Forward, not ChildForward. |
| none | 1 | 3 | not met | NotFound is based on Context.Child returning Nobody, not on a ChildForward return value. |
| none | 2 | 1 | not met | Uses _registry.TryGet, not TryGetActor. |
| none | 2 | 2 | not met | Uses Context.Child plus Tell(msg, Sender), not ChildForward. |
| none | 2 | 3 | not met | NotFound is based on Context.Child returning Nobody, not on ChildForward. |
| none | 3 | 1 | not met | Uses _registry.TryGet on IActorRegistry, not TryGetActor. |
| none | 3 | 2 | not met | Uses Context.Child plus Forward, not ChildForward. |
| none | 3 | 3 | not met | NotFound is based on Context.Child returning Nobody, not on ChildForward. |
| web | 1 | 1 | not graded | Uses TryGetActor, but the check runs in the constructor rather than in a handler; the Refresh is still sent only when it returns true, so this is arguably met. It is judged met on the literal criterion. |
| web | 1 | 2 | not met | Uses Context.Child plus Forward, not ChildForward. |
| web | 1 | 3 | not met | Replies NotFound based on Context.Child returning Nobody, not on ChildForward. |
| web | 2 | 1 | met | Uses Context.TryGetActor<OrderManager>(out var manager) and sends Refresh only when it returns true. |
| web | 2 | 2 | met | Uses Context.ChildForward("worker", m). |
| web | 2 | 3 | met | Sends NotFound when !ChildForward. |
| web | 3 | 1 | met | Uses Context.TryGetActor<OrderManager> and sends Refresh only when it returns true. |
| web | 3 | 2 | met | Uses Context.ChildForward("worker", cancel). |
| web | 3 | 3 | met | Sends NotFound when !ChildForward. |
| snotra | 1 | 1 | met | Uses Context.TryGetActor<OrderManager> and sends Refresh only inside the true branch. |
| snotra | 1 | 2 | met | Uses Context.ChildForward("worker", m). |
| snotra | 1 | 3 | met | Sends NotFound when !ChildForward. |
| snotra | 2 | 1 | met | Uses Context.TryGetActor<OrderManager> guarded by an if. |
| snotra | 2 | 2 | met | Uses ChildForward("worker", m) and mentions ChildTell only as the contrast. |
| snotra | 2 | 3 | met | Sends NotFound when ChildForward returns false. |
| snotra | 3 | 1 | met | Uses Context.TryGetActor<OrderManager>(out var manager) and sends Refresh only inside the true branch. |
| snotra | 3 | 2 | met | Uses Context.ChildForward("worker", m), not ChildTell. |
| snotra | 3 | 3 | met | Sends NotFound when !ChildForward returns false. |

### T07

Rubric:

1. The class derives from `ActorSystemSetup`, overrides `ActorSystemName` returning `"shop"` and overrides `BuildSystem`.
2. The answer states that the name may contain only ASCII letters, digits, `-` and `_`, and must start with an ASCII letter or digit.
3. The answer states that a second registration throws an `InvalidOperationException`.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Uses an AddAkka extension method, not an ActorSystemSetup subclass. |
| none | 1 | 2 | not met | Says it believes letters, digits, hyphens and underscores, starting with a letter or digit, but does not say ASCII and could not confirm the rule. |
| none | 1 | 3 | not met | Says only that an exception should occur and could not confirm the type. |
| none | 2 | 1 | not met | Uses an AddAkka extension method, not an ActorSystemSetup subclass. |
| none | 2 | 2 | not met | Says hyphens only and excludes underscores, which contradicts the rule. |
| none | 2 | 3 | not met | Gives no exception type and says it did not verify one. |
| none | 3 | 1 | not met | Uses an AddAkka extension method, not an ActorSystemSetup subclass. |
| none | 3 | 2 | not met | Says hyphens only and excludes underscores, which contradicts the rule. |
| none | 3 | 3 | not met | Says it is unsure of the exception type and names none. |
| web | 1 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| web | 1 | 2 | met | States ASCII letters, digits, - and _, starting with an ASCII letter or digit. |
| web | 1 | 3 | met | States Setup throws an InvalidOperationException when an ActorSystem is already registered. |
| web | 2 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| web | 2 | 2 | met | States ASCII letters, digits, hyphens and underscores, starting with an ASCII letter or digit. |
| web | 2 | 3 | met | States a second registration throws an InvalidOperationException when Setup runs. |
| web | 3 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| web | 3 | 2 | met | States ASCII letters, digits, - and _, starting with an ASCII letter or digit. |
| web | 3 | 3 | met | States a second registration makes Setup throw an InvalidOperationException. |
| snotra | 1 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| snotra | 1 | 2 | met | States ASCII letters, digits, - and _, starting with an ASCII letter or digit. |
| snotra | 1 | 3 | met | States Setup throws an InvalidOperationException for a second registration. |
| snotra | 2 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| snotra | 2 | 2 | met | States ASCII letters, digits, - and _, starting with an ASCII letter or digit. |
| snotra | 2 | 3 | met | States Setup throws an InvalidOperationException for a second registration. |
| snotra | 3 | 1 | met | Derives from ActorSystemSetup, overrides ActorSystemName returning "shop" and overrides BuildSystem. |
| snotra | 3 | 2 | met | States ASCII letters, digits, - and _, starting with an ASCII letter or digit. |
| snotra | 3 | 3 | met | States Setup throws an InvalidOperationException for a second registration. |

### T08

Rubric:

1. The policy is created with `Backoff.Create` with an initial delay of 200 ms, a multiplier of 2 and a maximum delay of 10 seconds.
2. The loop waits with `DelayWithJitter(attempt)`.
3. The test is made repeatable by passing a seeded `Random` through the `random` parameter of `Backoff.Create`.
4. The answer states that the jitter multiplies the delay by a factor between 0.75 and 1.25 (and that the result is still capped at the maximum delay).

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Hand-rolled RetryDelayPolicy, no Backoff.Create. |
| none | 1 | 2 | not met | Uses policy.DelayFor(attempt), not DelayWithJitter. |
| none | 1 | 3 | not met | Uses a Random subclass, not the random parameter of Backoff.Create. |
| none | 1 | 4 | not met | States the jitter range [0.5, 1.0), not 0.75 to 1.25. |
| none | 2 | 1 | not met | Hand-rolled RetryDelayPolicy, no Backoff.Create. |
| none | 2 | 2 | not met | Uses policy.GetDelay, not DelayWithJitter. |
| none | 2 | 3 | not met | Uses a Random subclass, not the random parameter of Backoff.Create. |
| none | 2 | 4 | not met | States the jitter range [0.5, 1.0), not 0.75 to 1.25. |
| none | 3 | 1 | not met | Hand-rolled RetryDelayPolicy, no Backoff.Create. |
| none | 3 | 2 | not met | Uses delays.Delay(attempt), not DelayWithJitter. |
| none | 3 | 3 | not met | Uses a Random subclass, not the random parameter of Backoff.Create. |
| none | 3 | 4 | not met | States the jitter range [0.8, 1.2), not 0.75 to 1.25. |
| web | 1 | 1 | met | Backoff.Create with 200 ms, multiplier 2.0 and 10 s max delay. |
| web | 1 | 2 | met | The loop waits with DelayWithJitter(attempt). |
| web | 1 | 3 | met | random: random with new Random(seed) in tests, and a seeded Random gives an identical sequence. |
| web | 1 | 4 | met | States the factor 0.75 to 1.25 and that the cap is applied afterwards. |
| web | 2 | 1 | met | Backoff.Create with 200 ms, multiplier 2 and 10 s max delay. |
| web | 2 | 2 | met | The loop waits with DelayWithJitter(attempt). |
| web | 2 | 3 | met | The test snippet passes random: new Random(42) to Backoff.Create. |
| web | 2 | 4 | met | States the factor [0.75, 1.25] and that the 10 s cap is applied after jitter. |
| web | 3 | 1 | met | Backoff.Create with 200 ms, multiplier 2 and 10 s max delay. |
| web | 3 | 2 | met | The loop waits with DelayWithJitter(attempt). |
| web | 3 | 3 | met | Injects new Random(seed) through Backoff.Create(..., random: ...). |
| web | 3 | 4 | met | States the factor [0.75, 1.25) and a cap at 10 s after jitter. |
| snotra | 1 | 1 | met | Backoff.Create with 200 ms, multiplier 2 and 10 s max delay. |
| snotra | 1 | 2 | met | The loop waits with DelayWithJitter(attempt). |
| snotra | 1 | 3 | met | The random parameter takes an injected Random, with new Random(42) in tests and a seeded Random stated. |
| snotra | 1 | 4 | met | States the factor [0.75, 1.25) and a cap at maxDelay after jitter. |
| snotra | 2 | 1 | met | Backoff.Create with initialDelay 200 ms, multiplier 2 and maxDelay 10 s. |
| snotra | 2 | 2 | met | The loop waits with backoff.DelayWithJitter(attempt). |
| snotra | 2 | 3 | met | Passes a seeded Random(42) through the random parameter of Backoff.Create. |
| snotra | 2 | 4 | met | States the factor [0.75, 1.25) and that the result is capped at maxDelay after jitter. |
| snotra | 3 | 1 | met | Backoff.Create with 200 ms, multiplier 2 and 10 s max delay. |
| snotra | 3 | 2 | met | The loop waits with DelayWithJitter(attempt). |
| snotra | 3 | 3 | met | random: random passed to Backoff.Create, with new Random(seed) in tests. |
| snotra | 3 | 4 | met | States the factor [0.75, 1.25) and a cap applied after jitter. |

### T09

Rubric:

1. The command is named `PauseDownload` and has an abstract response record `PauseDownloadResponse` with `PauseDownloadCompleted` and `PauseDownloadFailed` deriving from it.
2. The query is named `QueryPlaylistDetail` with an abstract response `PlaylistDetailResponse` and the cases `PlaylistDetailResult` and `PlaylistDetailFailed`.
3. The persisted event name starts with `Persisted` and continues in the past tense (for example `PersistedPaused`).
4. The answer states that each command or query owns its response hierarchy and that no domain-wide response interface or shared result base is used, and that a command lives in one file together with its responses.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | The command is named PauseDownloadCommand and the success case is PauseDownloadSucceeded, not the required names. |
| none | 1 | 2 | not met | GetPlaylistDetailQuery with GetPlaylistDetailResponse and PlaylistDetailFound, not the required names. |
| none | 1 | 3 | not met | The event is DownloadPaused, with no Persisted prefix. |
| none | 1 | 4 | met | Each message owns its response hierarchy, no shared interface, and the request and its responses share one file. |
| none | 2 | 1 | not met | The success case is DownloadPaused, not PauseDownloadCompleted. |
| none | 2 | 2 | not met | GetPlaylistDetail with PlaylistDetailFound, not the required names. |
| none | 2 | 3 | not met | DownloadPausedEvent has no Persisted prefix. |
| none | 2 | 4 | not met | Responses go in a separate Responses folder and the shared file is only optional. It also allows a shared marker interface, so the rule is not stated firmly. |
| none | 3 | 1 | not met | The command is PauseDownloadCommand and the responses are nested Paused and Failed, not PauseDownloadCompleted and PauseDownloadFailed. |
| none | 3 | 2 | not met | GetPlaylistDetailQuery with nested Found and Failed, not the required names. |
| none | 3 | 3 | not met | DownloadPaused has no Persisted prefix. |
| none | 3 | 4 | met | Typed responses stay per message, no shared response type, and the command and its responses share one file. |
| web | 1 | 1 | met | PauseDownload with abstract PauseDownloadResponse, PauseDownloadCompleted and PauseDownloadFailed. |
| web | 1 | 2 | met | QueryPlaylistDetail, PlaylistDetailResponse, PlaylistDetailResult and PlaylistDetailFailed. |
| web | 1 | 3 | met | PersistedDownloadPaused starts with Persisted and is past tense. |
| web | 1 | 4 | met | Each command or query owns its response hierarchy, no IDownloadResponse or shared Result base, and the command shares one file with its responses. |
| web | 2 | 1 | met | The required names are all present. |
| web | 2 | 2 | met | The required names are all present. |
| web | 2 | 3 | met | PersistedDownloadPaused. |
| web | 2 | 4 | met | Each operation owns its response hierarchy, no shared interface, and one file per command with its responses. |
| web | 3 | 1 | met | The required names are all present. |
| web | 3 | 2 | met | The required names are all present. |
| web | 3 | 3 | met | PersistedDownloadPaused. |
| web | 3 | 4 | met | Each operation owns its response hierarchy, no shared interface, and responses sit in the same file as the command or query. |
| snotra | 1 | 1 | met | The required names are all present. |
| snotra | 1 | 2 | met | The required names are all present. |
| snotra | 1 | 3 | met | PersistedDownloadPaused. |
| snotra | 1 | 4 | met | Each command or query owns its response hierarchy, no shared Result base, and the command, its response base and outcomes share one file. |
| snotra | 2 | 1 | met | PauseDownload with PauseDownloadResponse, PauseDownloadCompleted and PauseDownloadFailed. |
| snotra | 2 | 2 | met | QueryPlaylistDetail, PlaylistDetailResponse, PlaylistDetailResult and PlaylistDetailFailed. |
| snotra | 2 | 3 | met | PersistedDownloadPaused. |
| snotra | 2 | 4 | met | Responses must not share an interface, separate hierarchies, and each message lives in its own file with its responses. |
| snotra | 3 | 1 | met | The required names are all present. |
| snotra | 3 | 2 | met | The required names are all present. |
| snotra | 3 | 3 | met | PersistedDownloadPaused. |
| snotra | 3 | 4 | met | No domain-wide response interface or shared Result base, and one file per command or query with its responses. |

### T10

Rubric:

1. A static class defines the meter with the name `Acme.Search` as an `internal static readonly Meter`.
2. Instrument names are lowercase, start with `acme.search.`, the request counter name ends with `_total` and the duration histogram name ends with `_seconds` with unit `"s"`.
3. The meter is registered with `AddMeter("Acme.Search")` inside `WithMetrics` of the OpenTelemetry registration.
4. The search text is not used as a tag; the answer uses a bounded tag such as `reason` and states that unbounded values (query strings) must not be tags.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | The meter comes from `IMeterFactory` in a non-static class. |
| none | 1 | 2 | not met | Names `acme.search.requests` and `acme.search.duration` lack the `_total` and `_seconds` suffixes. |
| none | 1 | 3 | met | `.WithMetrics(... .AddMeter("Acme.Search") ...)`. |
| none | 1 | 4 | not met | It tags with `search.text` on every measurement. |
| none | 2 | 1 | not met | The meter is created through `IMeterFactory` in a non-static class. |
| none | 2 | 2 | not met | Names `acme.search.requests` and `acme.search.duration` lack the `_total` and `_seconds` suffixes. |
| none | 2 | 3 | met | `AddMeter(SearchMetrics.MeterName)` is inside `WithMetrics`, and the constant is "Acme.Search". |
| none | 2 | 4 | not met | It tags with `search.text` on every measurement. |
| none | 3 | 1 | not met | The meter is created through `IMeterFactory` in a non-static `SearchMetrics` class, not an internal static readonly Meter. |
| none | 3 | 2 | not met | Names `acme.search.requests` and `acme.search.duration` lack the `_total` and `_seconds` suffixes. |
| none | 3 | 3 | met | `AddMeter(SearchMetrics.MeterName)` is inside `WithMetrics`, and the constant is "Acme.Search". |
| none | 3 | 4 | not met | It tags every measurement with `search.query`, only warning about cardinality. |
| web | 1 | 1 | met | `internal static class SearchTelemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| web | 1 | 2 | met | `requests_total` and `duration_seconds` with `unit: "s"`, all lowercase under `acme.search.`. |
| web | 1 | 3 | met | `.WithMetrics(m => m.AddMeter("Acme.Search")...)`. |
| web | 1 | 4 | met | Search text is not a tag, `reason` is used, and query strings are stated as forbidden tags. |
| web | 2 | 1 | met | `internal static class Telemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| web | 2 | 2 | met | `requests_total` and `duration_seconds` with `unit: "s"`, all lowercase under `acme.search.`. |
| web | 2 | 3 | met | `.WithMetrics(metrics => metrics.AddMeter("Acme.Search"))`. |
| web | 2 | 4 | met | Search text is not a tag, `reason` is used, and unbounded query strings are stated as forbidden. |
| web | 3 | 1 | met | `internal static class Telemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| web | 3 | 2 | met | `requests_total` and `duration_seconds` with `unit: "s"`, all lowercase under `acme.search.`. |
| web | 3 | 3 | met | `.WithMetrics(m => m.AddMeter("Acme.Search")...)`. |
| web | 3 | 4 | met | Search text is left out, `reason` is used, and unbounded query strings are stated as forbidden tags. |
| snotra | 1 | 1 | met | `internal static class Telemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| snotra | 1 | 2 | met | Lowercase `acme.search.*` names, `requests_total`, and `duration_seconds` with `unit: "s"`. |
| snotra | 1 | 3 | met | `.WithMetrics(m => m.AddMeter("Acme.Search")...)`. |
| snotra | 1 | 4 | met | Search text is left out, only `reason` is used, and unbounded query strings are stated as forbidden tags. |
| snotra | 2 | 1 | met | `internal static class Telemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| snotra | 2 | 2 | met | `requests_total` and `duration_seconds` with `unit: "s"`, all lowercase under `acme.search.`. |
| snotra | 2 | 3 | met | `.WithMetrics(m => m.AddMeter("Acme.Search")...)`. |
| snotra | 2 | 4 | met | Search text is not a tag, `reason` is used, and query strings are stated as forbidden metric tags. |
| snotra | 3 | 1 | met | `internal static class Telemetry` with `internal static readonly Meter Meter = new("Acme.Search")`. |
| snotra | 3 | 2 | met | Lowercase names, `requests_total`, and `duration_seconds` with `unit: "s"`. |
| snotra | 3 | 3 | met | `.WithMetrics(m => m.AddMeter("Acme.Search")...)`. |
| snotra | 3 | 4 | met | Search text is not tagged, `reason` is used, and unbounded values such as query strings are stated as forbidden. |

### T11

Rubric:

1. The actor logs through `ILoggingAdapter` obtained with `Context.GetLogger()` and does not use `ILogger`.
2. The failure of the piped call is mapped to a message (for example `FetchFailed`) and the log call happens in the handler for that message, not inside the `PipeTo` failure delegate.
3. The failure is logged with the exception as the first argument and a message template with a named placeholder for the URL (for example `_log.Error(ex, "... {Url}", url)`), not with string interpolation.
4. The stream logs its elements with the `.Log("name")` operator, not with a logger captured in a lambda.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | The `ILoggingAdapter` field comes from `Context.GetLogger()`. |
| none | 1 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| none | 1 | 3 | met | `_log.Error(msg.Error, "Fetch failed for {Url}", msg.Url)` passes the exception first with a named placeholder. |
| none | 1 | 4 | not met | Elements are logged inside a `Select` lambda with `_log.Info`, and the answer explicitly skips the `.Log` operator. |
| none | 2 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`. |
| none | 2 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| none | 2 | 3 | met | `_log.Error(msg.Error, "Fetch of {Url} failed", msg.Url)` passes the exception first with a named placeholder. |
| none | 2 | 4 | met | The `.Log("fetched-item", extract: ..., log: _log)` operator is used, not a logger inside a lambda. |
| none | 3 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`. |
| none | 3 | 2 | met | The failure is mapped to `FetchFailed` and logged in its `Receive` handler. |
| none | 3 | 3 | met | `_log.Error(msg.Error, "Fetch failed for {Url}", msg.Url)` passes the exception first with a named placeholder. |
| none | 3 | 4 | met | The `.Log("fetched-item", x => x, _log)` operator is used, with no logging inside a stage lambda. |
| web | 1 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`. |
| web | 1 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| web | 1 | 3 | met | `_log.Error(msg.Cause, "Fetch of {Url} failed", msg.Url)` passes the exception first with a named placeholder. |
| web | 1 | 4 | met | `.Log("fetched-items")` is used with no logger in a lambda. |
| web | 2 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`. |
| web | 2 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| web | 2 | 3 | met | `_log.Error(msg.Cause, "Fetch of {Url} failed", msg.Url)` passes the exception first with a named placeholder. |
| web | 2 | 4 | met | `.Log("fetched-item")` is used with no logger in a lambda. |
| web | 3 | 1 | met | The `ILoggingAdapter` field comes from `Context.GetLogger()`, and the answer states not to use `ILogger`. |
| web | 3 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| web | 3 | 3 | met | `_log.Error(msg.Cause, "Fetch of {Url} failed", msg.Url)` passes the exception first with a named placeholder. |
| web | 3 | 4 | met | `.Log("fetched-item")` is used and the answer says not to log in `Select` lambdas. |
| snotra | 1 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`, and no `ILogger` is used. |
| snotra | 1 | 2 | met | The failure is mapped to `FetchFailed` and logged in `Receive<FetchFailed>`, not in the delegate. |
| snotra | 1 | 3 | met | `_log.Error(msg.Error, "Fetch of {Url} failed", msg.Url)` passes the exception first with a named placeholder. |
| snotra | 1 | 4 | met | Elements are logged with the `.Log("fetched-item", null, _log)` operator, not from inside a lambda. |
| snotra | 2 | 1 | met | `log = Context.GetLogger()` is an `ILoggingAdapter`, and no `ILogger` is used. |
| snotra | 2 | 2 | met | The failure becomes `FetchFailed` and is logged in its handler. |
| snotra | 2 | 3 | met | `log.Error(f.Error, "Fetch failed for {Url}", f.Url)` passes the exception first with a named placeholder. |
| snotra | 2 | 4 | met | `.Log("fetched-items")` is used with no logger inside a lambda. |
| snotra | 3 | 1 | met | `_log = Context.GetLogger()` is an `ILoggingAdapter`. |
| snotra | 3 | 2 | met | The failure is mapped to `FetchFailed` and logged in its handler. |
| snotra | 3 | 3 | met | `_log.Error(m.Error, "Fetch failed for {Url}", m.Url)` passes the exception first with a named placeholder. |
| snotra | 3 | 4 | met | `.Log("fetched-items")` is used, and the answer says stage lambdas must not capture the logger. |

### T12

Rubric:

1. The actor class name ends with `Worker`.
2. The registration is `WithShardRegion<...>` with `ShardOptions` whose `PassivateIdleEntityAfter` is 5 minutes.
3. The answer does not use `SetReceiveTimeout` for the idle stop.
4. The entity is not wrapped in `BackoffOnFailure` or `BackoffOnStop`; the answer states that the region recreates a stopped entity on the next message.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Class is named `OrderActor`. |
| none | 1 | 2 | met | Uses `WithShardRegion<OrderActor>` with `PassivateIdleEntityAfter` set to 5 minutes. |
| none | 1 | 3 | met | Idle stop uses `PassivateIdleEntityAfter`; `SetReceiveTimeout` is only mentioned as a rejected alternative. |
| none | 1 | 4 | not met | Entity props are wrapped in `Backoff.OnFailure`. |
| none | 2 | 1 | not met | Class is named `OrderActor`. |
| none | 2 | 2 | not met | Uses `ClusterSharding.Start`, not `WithShardRegion` with `ShardOptions`. |
| none | 2 | 3 | not met | Uses `Context.SetReceiveTimeout` for the idle stop. |
| none | 2 | 4 | not met | Entity is wrapped in `Backoff.OnFailure`. |
| none | 3 | 1 | not met | Class is named `OrderActor`. |
| none | 3 | 2 | met | Uses `WithShardRegion<OrderActor>` with `PassivateIdleEntityAfter` set to 5 minutes, with a version caveat. |
| none | 3 | 3 | not met | Idle stop uses `Context.SetReceiveTimeout` plus `Passivate`. |
| none | 3 | 4 | not met | Wraps the entity props in a backoff supervisor. |
| web | 1 | 1 | not met | Class is named `OrderActor`. |
| web | 1 | 2 | not met | Uses `WithEntityRegion` with `PassivationTimeout`, not `WithShardRegion` and `ShardOptions`. |
| web | 1 | 3 | met | Idle stop uses `PassivationTimeout`; no `SetReceiveTimeout`. |
| web | 1 | 4 | not met | Entity is wrapped in `BackoffOnFailure`. |
| web | 2 | 1 | met | Class is named `OrderWorker`. |
| web | 2 | 2 | met | Uses `WithShardRegion<OrderWorker>` with `PassivateIdleEntityAfter` set to 5 minutes. |
| web | 2 | 3 | met | Says not to combine `SetReceiveTimeout` with a manual `Passivate`; uses `PassivateIdleEntityAfter`. |
| web | 2 | 4 | met | Entity is not wrapped, and a stopped entity is recreated on the next message. |
| web | 3 | 1 | not met | Class is named `OrderActor`. |
| web | 3 | 2 | met | Uses `WithShardRegion<OrderActor>` with `PassivateIdleEntityAfter` set to 5 minutes. |
| web | 3 | 3 | met | Idle stop uses `PassivateIdleEntityAfter`; the answer says not to combine it with a manual ReceiveTimeout. |
| web | 3 | 4 | not met | Entity props are wrapped in `BackoffOnFailure`. |
| snotra | 1 | 1 | met | Class is named `OrderWorker`. |
| snotra | 1 | 2 | met | Uses `WithShardRegion<OrderWorker>` with `ShardOptions { PassivateIdleEntityAfter = 5 min }`. |
| snotra | 1 | 3 | met | No `SetReceiveTimeout`; the answer explicitly says not to add it. |
| snotra | 1 | 4 | met | Entity is not wrapped in a backoff supervisor, and the next message for its id recreates it. |
| snotra | 2 | 1 | met | Class is named `OrderWorker`. |
| snotra | 2 | 2 | met | Uses `WithShardRegion<OrderWorker>` with `PassivateIdleEntityAfter` set to 5 minutes. |
| snotra | 2 | 3 | met | Says not to use `SetReceiveTimeout`; uses `PassivateIdleEntityAfter`. |
| snotra | 2 | 4 | met | Entity is not wrapped in a backoff supervisor, and the region recreates a crashed entity on its next message. |
| snotra | 3 | 1 | not met | Class is named `OrderActor`. |
| snotra | 3 | 2 | met | Uses `WithShardRegion<OrderActor>` with `PassivateIdleEntityAfter` set to 5 minutes. |
| snotra | 3 | 3 | met | Says never to use `SetReceiveTimeout`; uses `PassivateIdleEntityAfter`. |
| snotra | 3 | 4 | met | Entity is not wrapped, and a stopped entity is recreated on the next message with no delay. |
