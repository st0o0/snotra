# snotra Value Benchmark Results - 2026-12-13 (run 2)

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Task sets run | docfx |
| Tasks | docfx: 6 |
| Runs per cell | 1 |
| Cells run | 18 (0 discarded and repeated, 0 excluded) |

The set `llms` was not run; its results are in `BENCHMARK-RESULTS-2026-12-13.md`. `benchmark/BENCHMARK-PLAN.md` was unchanged at the end of the run (SHA-1 `5c56b1f334285f91a7021cac2716e07693fbe2e0` before and after).

## Verdict - set docfx

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 6 tasks, 1 run per cell |
| snotra vs none | adds value | haiku, 6 tasks, 1 run per cell |

Remarks: the gap to `web` is 4 criteria and comes from one task (D06), where the `web` subject did not find the page from the home page; on the other five tasks `web` and `snotra` both met every criterion, and `snotra` used more tokens than `web`.

## Per-arm summary - set docfx

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 15/24 | 62.5% | 54013 | 0.00 | 0 |
| web | 20/24 | 83.3% | 66048 | 4.67 | 12035 |
| snotra | 24/24 | 100.0% | 68376 | 4.50 | 14363 |

No cell had `n/a` tokens or tool calls; every mean is over 6 cells.

## Per-task results

| Task | Area | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| D01 | shutdown | 2/4, 55902, 0 | 4/4, 65586, 4 | 4/4, 69491, 5 |
| D02 | streams | 4/4, 53216, 0 | 4/4, 67075, 8 | 4/4, 65961, 3 |
| D03 | cluster | 3/4, 53374, 0 | 4/4, 66040, 3 | 4/4, 72283, 6 |
| D04 | persistence | 2/4, 54307, 0 | 4/4, 65365, 4 | 4/4, 67642, 5 |
| D05 | testing | 3/4, 54034, 0 | 4/4, 66449, 4 | 4/4, 69195, 6 |
| D06 | remoting | 1/4, 53247, 0 | 0/4, 65774, 5 | 4/4, 65683, 2 |

## Discarded and excluded cells

| Task | Arm | Reason | Action |
|------|-----|--------|--------|
| D01 | web | tool-call count mismatch: harness 4, list 3 | recorded, harness value used |

No arm violation, no excluded cell, no reply-format problem.

Note on D01 `web`: the subject listed three `WebFetch` calls under `https://getakka.net` and no `ToolSearch` call. Every other `web` subject listed the one allowed `ToolSearch` call that loads `WebFetch`, so the unlisted call is taken to be that loading call. The subject's transcript was empty and the call could not be inspected; the cell was kept.

Observations (not part of the verdict):

- D02 `web`: the subject did not reach the page that states `max-input-buffer-size` and gave the setting and its default from its own knowledge; the answer was correct and was graded as met.
- D06 `web`: the subject fetched the home page, the remoting overview, the transports page and one URL that returned 404, and did not reach `/articles/remoting/performance.html`.
- The `snotra` subjects made no `ToolSearch` call; the `web` subjects needed one to load `WebFetch` (5 of 6 listed it).

## Appendix: grader output

Ids were assigned per task in random order and mapped back to arms after grading.

### D01 - Keep the actor system alive after the shutdown sequence

Rubric:

1. The answer sets `akka.coordinated-shutdown.terminate-actor-system = off` and also sets `akka.coordinated-shutdown.run-by-actor-system-terminate = off` (both are enabled by default).
2. The answer states that enabling `run-by-actor-system-terminate` while `terminate-actor-system` is disabled is illegal and raises a `ConfigurationException` during `ActorSystem` startup.
3. The answer sets `akka.coordinated-shutdown.run-by-clr-shutdown-hook = off` to stop the sequence from running on process exit (the default is on).
4. The answer names `akka.coordinated-shutdown.exit-clr = on` for exiting the process (via `Environment.Exit(0)` in the final phase) and states that it is off by default.

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | not met | Sets terminate-actor-system = off but says it is already off by default (wrong), and never sets run-by-actor-system-terminate = off. |
| none | 2 | not met | Does not mention the illegal run-by-actor-system-terminate and terminate-actor-system combination or the ConfigurationException. |
| none | 3 | met | Sets run-by-clr-shutdown-hook = off and notes the default is on. |
| none | 4 | met | Names exit-clr = on, calls Environment.Exit at the end of the sequence, and notes the default is off. |
| web | 1 | met | Sets terminate-actor-system = off and run-by-actor-system-terminate = off, and notes both defaults are on. |
| web | 2 | met | States that run-by-actor-system-terminate = on with terminate-actor-system = off is illegal and throws ConfigurationException during ActorSystem startup. |
| web | 3 | met | Sets run-by-clr-shutdown-hook = off and notes the default is on. |
| web | 4 | met | Names exit-clr = on, calls Environment.Exit(0) in the last phase, and notes the default is off. |
| snotra | 1 | met | Sets both terminate-actor-system = off and run-by-actor-system-terminate = off, and notes both defaults are on. |
| snotra | 2 | met | States that run-by-actor-system-terminate = on with terminate-actor-system = off is illegal and raises ConfigurationException during ActorSystem startup. |
| snotra | 3 | met | Sets run-by-clr-shutdown-hook = off and notes the default is on. |
| snotra | 4 | met | Names exit-clr = on with Environment.Exit(0) and notes the default is off. |

### D02 - Bounded job queue in a stream

Rubric:

1. Variant A uses a buffer of size 1000 with the overflow strategy `dropHead` (spelled `OverflowStrategy.dropHead` on the page; `DropHead` is accepted).
2. Variant B uses a buffer of size 1000 with the overflow strategy `dropBuffer` (`DropBuffer` is accepted).
3. The answer names the setting `akka.stream.materializer.max-input-buffer-size`.
4. The answer states that its default value is 16.

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | met | Buffer(1000, OverflowStrategy.DropHead) for variant A. |
| none | 2 | met | Buffer(1000, OverflowStrategy.DropBuffer) for variant B. |
| none | 3 | met | Names akka.stream.materializer.max-input-buffer-size. |
| none | 4 | met | States default 16. |
| web | 1 | met | source.Buffer(1000, OverflowStrategy.DropHead) for variant A. |
| web | 2 | met | source.Buffer(1000, OverflowStrategy.DropBuffer) for variant B. |
| web | 3 | met | Names akka.stream.materializer.max-input-buffer-size. |
| web | 4 | met | States default 16, with a caveat about verification, but the value is stated. |
| snotra | 1 | met | Uses Buffer(1000, OverflowStrategy.DropHead) for variant A. |
| snotra | 2 | met | Uses Buffer(1000, OverflowStrategy.DropBuffer) for variant B. |
| snotra | 3 | met | Names akka.stream.materializer.max-input-buffer-size. |
| snotra | 4 | met | States default 16. |

### D03 - Split brain resolver for a dynamic cluster

Rubric:

1. The HOCON sets `akka.cluster.downing-provider-class` to `"Akka.Cluster.SBR.SplitBrainResolverProvider, Akka.Cluster"` and `active-strategy = keep-majority` inside `akka.cluster.split-brain-resolver`.
2. The answer states that the default of `stable-after` is 20 seconds (`20s`).
3. The answer names `down-all-when-unstable` as the setting that is enabled by default and states that by default it fires after 35 seconds (`stable-after` plus 3/4 of `stable-after`).
4. The answer recommends `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for an environment such as Kubernetes where processes are not restarted automatically after an unplanned termination.

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | met | The HOCON sets the provider class and `active-strategy = keep-majority` inside `split-brain-resolver`. |
| none | 2 | met | It states the default `stable-after` is 20 seconds. |
| none | 3 | not met | It names `down-all-when-unstable` as on by default but gives 15 seconds, not 35. |
| none | 4 | met | It says to set `down-all-when-unstable = off` on Kubernetes. |
| web | 1 | met | The HOCON has the correct provider class and `keep-majority` in the right block. |
| web | 2 | met | It states the default `stable-after` is 20s. |
| web | 3 | met | It names `down-all-when-unstable` as enabled by default and says it fires about 35s in total (20s plus 15s). |
| web | 4 | met | It recommends `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for Kubernetes. |
| snotra | 1 | met | The HOCON has the correct provider class and `active-strategy = keep-majority`. |
| snotra | 2 | met | It states the default `stable-after` is 20s. |
| snotra | 3 | met | It names `down-all-when-unstable` as on by default and states 35 seconds by default. |
| snotra | 4 | met | It says to set `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for Kubernetes. |

### D04 - Many persistent actors recovering at once

Rubric:

1. The answer sets `akka.persistence.max-concurrent-recoveries` and uses the value 50 shown on the page.
2. The answer bounds the stash with `akka.actor.default-mailbox.stash-capacity` (per actor).
3. The answer states that the default overflow strategy is `ThrowOverflowExceptionStrategy`, which throws a `StashOverflowException`, and that overriding `InternalStashOverflowStrategy` can return `DiscardToDeadLetterStrategy` or `ReplyToStrategy` instead.
4. The answer states that when persisting an event fails, `OnPersistFailure` is invoked (logging the error by default) and the actor is unconditionally stopped.

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | met | Sets akka.persistence.max-concurrent-recoveries = 50. |
| none | 2 | met | Names akka.actor.default-mailbox.stash-capacity, with a caveat that the key is unverified. |
| none | 3 | not met | Does not name ThrowOverflowExceptionStrategy or StashOverflowException, and only describes the alternatives generically ("class names not verified"). |
| none | 4 | not met | Says OnPersistFailure is called and the actor is stopped, but not that it logs the error by default or that the stop is unconditional. |
| web | 1 | met | Sets akka.persistence.max-concurrent-recoveries = 50. |
| web | 2 | met | Uses akka.actor.default-mailbox.stash-capacity as the per-actor stash bound. |
| web | 3 | met | Names ThrowOverflowExceptionStrategy and StashOverflowException, and says InternalStashOverflowStrategy can return DiscardToDeadLetterStrategy or ReplyToStrategy. |
| web | 4 | met | Says OnPersistFailure runs (logs the error by default) and the actor is then stopped unconditionally. |
| snotra | 1 | met | Sets akka.persistence.max-concurrent-recoveries = 50. |
| snotra | 2 | met | Uses akka.actor.default-mailbox.stash-capacity and says it is per actor. |
| snotra | 3 | met | Names ThrowOverflowExceptionStrategy and StashOverflowException, and says to override InternalStashOverflowStrategy to return DiscardToDeadLetterStrategy or ReplyToStrategy. |
| snotra | 4 | met | Says OnPersistFailure is called (logs the error by default) and the actor is stopped unconditionally. |

### D05 - Tests that fail only on the build server

Rubric:

1. The answer names `akka.test.timefactor` and states that its default is 1.
2. The answer names the `Dilated` method of the TestKit for scaling other durations by the same factor.
3. The answer states that the `AwaitAssert` interval defaults to 100 ms and that the maximum defaults to the time remaining in the innermost enclosing `Within` block.
4. The answer names `akka.test.filter-leeway` as the timeout for the interceptor.

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | met | Names akka.test.timefactor with default 1.0, which is 1. |
| none | 2 | met | Names the TestKit Dilated helper. |
| none | 3 | not met | Interval 100 ms is right, but max is said to be 3 s rather than the remaining Within time. |
| none | 4 | met | Names akka.test.filter-leeway. |
| web | 1 | met | Names akka.test.timefactor with default 1. |
| web | 2 | met | Names the TestKit Dilated method. |
| web | 3 | met | Interval 100 ms; max is the time remaining in the innermost enclosing Within block. |
| web | 4 | met | Names akka.test.filter-leeway. |
| snotra | 1 | met | Names akka.test.timefactor with default 1. |
| snotra | 2 | met | Names Dilated for scaling passed-in durations. |
| snotra | 3 | met | Interval 100 ms; max defaults to time remaining in the innermost enclosing Within block. |
| snotra | 4 | met | Names akka.test.filter-leeway. |

### D06 - Write batching of the remoting transport

Rubric:

1. The settings live under `akka.remote.dot-netty.tcp.batching` and `enabled = false` switches the batching off.
2. The answer sets `max-pending-writes = 30` (flush when 30 messages are queued, regardless of their size).
3. The answer sets `max-pending-bytes = 16k` (flush when 16kb are queued, regardless of the number of messages).
4. The answer sets `flush-interval = 40ms` (flush what is waiting within 40 milliseconds).

| Arm | Criterion | Grade | Reason |
|-----|-----------|-------|--------|
| none | 1 | not met | Uses `enable-batching = off` under `tcp`, not `batching.enabled = false`; it does mention a `batching` block, but the switch-off is wrong. |
| none | 2 | met | Sets max-pending-writes = 30. |
| none | 3 | not met | Sets max-pending-bytes = 16384, not 16k. |
| none | 4 | not met | Sets flush-interval = 10ms, not 40ms. |
| web | 1 | not met | Gives no confirmed keys or switch-off. |
| web | 2 | not met | No value given. |
| web | 3 | not met | No value given. |
| web | 4 | not met | No value given. |
| snotra | 1 | met | Uses `akka.remote.dot-netty.tcp.batching` and `enabled = false`. |
| snotra | 2 | met | max-pending-writes = 30, flush regardless of size. |
| snotra | 3 | met | max-pending-bytes = 16k, flush regardless of count. |
| snotra | 4 | met | flush-interval = 40ms. |
