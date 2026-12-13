# snotra Value Benchmark Results - 2026-12-13 (run 3)

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Task sets run | docfx |
| Tasks | docfx: 6 |
| Runs per cell | 3 |
| Runs | 54 (0 discarded and repeated, 0 excluded) |

snotra version under test: `0.1.0-local.20261213b`, built from commit `cfdae94`. It contains the changes `tighten-search-read-handoff` (headings matched by plain text, several sections per `read_page` call) and `refine-search-ranking` (word forms, heading share). The run of the same day in `BENCHMARK-RESULTS-2026-12-13-2.md` used the version before those changes, with 1 run per cell.

The set `llms` was not run. `benchmark/BENCHMARK-PLAN.md` was unchanged at the end of the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e` before and after).

## Verdict - set docfx

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 6 tasks, 3 runs per cell |
| snotra vs none | adds value | haiku, 6 tasks, 3 runs per cell |

Remarks: the gap to `web` is 8 criteria and all of it is D06, where no `web` run reached the page that holds the answer; on the other five tasks both arms met every criterion in every run, `snotra` with fewer tool calls (3.17 against 5.28) and slightly more tokens (67274 against 66461).

## Per-arm summary - set docfx

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 43/72 | 59.7% | 53871 | 0.00 | 0 |
| web | 64/72 | 88.9% | 66461 | 5.28 | 12590 |
| snotra | 72/72 | 100.0% | 67274 | 3.17 | 13403 |

No run had `n/a` tokens or tool calls; every mean is over 18 runs.

## Per-task results

Criteria are summed over the 3 runs (12 per cell); tokens and tool calls are means over the 3 runs.

| Task | Area | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| D01 | shutdown | 3/12, 54152, 0.00 | 12/12, 66821, 3.33 | 12/12, 66768, 3.00 |
| D02 | streams | 12/12, 53223, 0.00 | 12/12, 68027, 9.00 | 12/12, 65299, 2.67 |
| D03 | cluster | 8/12, 53613, 0.00 | 12/12, 65175, 3.00 | 12/12, 69741, 2.00 |
| D04 | persistence | 3/12, 54457, 0.00 | 12/12, 66184, 5.33 | 12/12, 68063, 3.33 |
| D05 | testing | 9/12, 54336, 0.00 | 12/12, 66413, 5.33 | 12/12, 68583, 5.67 |
| D06 | remoting | 8/12, 53442, 0.00 | 4/12, 66146, 5.67 | 12/12, 65189, 2.33 |

## Stability - set docfx

Number of graded runs in which every criterion of the task was met. This table does not enter the verdict.

| Task | none | web | snotra |
|------|------|-----|--------|
| D01 | 0/3 | 3/3 | 3/3 |
| D02 | 3/3 | 3/3 | 3/3 |
| D03 | 0/3 | 3/3 | 3/3 |
| D04 | 0/3 | 3/3 | 3/3 |
| D05 | 0/3 | 3/3 | 3/3 |
| D06 | 2/3 | 0/3 | 3/3 |

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| D05 | web | 1 | tool-call count mismatch: harness 7, list 6 | recorded, harness value used |
| D05 | web | 2 | tool-call count mismatch: harness 5, list 4 | recorded, harness value used |

No arm violation, no excluded run, no reply-format problem. In both mismatches every listed call is a `WebFetch` under `https://getakka.net` (or the one allowed `ToolSearch`), and the difference is one call; the transcripts were empty and the unlisted call could not be inspected. The runs were kept.

Observations (not part of the verdict):

- D06 `web`: run 1 found no batching content; runs 2 and 3 reached the configuration reference page `/articles/configuration/modules/akka.remote.html`, which holds `enabled` and `max-pending-writes` but not the three flush conditions. No `web` run reached `/articles/remoting/performance.html`.
- D06 `none`: two of three runs gave the documented values from memory, one gave none.
- D02 `web`: all three runs stated the default 16 from the model's own knowledge and said so; the page that states it was not reached. Mean 9.00 tool calls, the highest of any cell.
- `snotra`: 12 of 18 runs read several sections of one page in a single `read_page` call. D05 stayed the most expensive `snotra` cell (5.67 calls): the subjects search three times, once per part of the question, before reading.
- Compared with the 1-run report of the same day, the `snotra` arm went from 4.50 to 3.17 mean tool calls and from 68376 to 67274 mean tokens, the `web` arm from 4.67 to 5.28 calls and from 66048 to 66461 tokens. The earlier figures are from 6 runs, these from 18, so part of the difference is sampling.

## Appendix: grader output

One grader per task received the 9 answers of the task (3 arms, 3 runs) under opaque ids in random order; ids were mapped back to arm and run after grading. Each table gives every grade; the grader's reason is quoted for every `not met`. For a `met` grade the reason restated the criterion and is left out.

### D01 - Keep the actor system alive after the shutdown sequence

Rubric:

1. The answer sets `akka.coordinated-shutdown.terminate-actor-system = off` and also sets `akka.coordinated-shutdown.run-by-actor-system-terminate = off` (both are enabled by default).
2. The answer states that enabling `run-by-actor-system-terminate` while `terminate-actor-system` is disabled is illegal and raises a `ConfigurationException` during `ActorSystem` startup.
3. The answer sets `akka.coordinated-shutdown.run-by-clr-shutdown-hook = off` to stop the sequence from running on process exit (the default is on).
4. The answer names `akka.coordinated-shutdown.exit-clr = on` for exiting the process (via `Environment.Exit(0)` in the final phase) and states that it is off by default.

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | not met | not met | met | not met | 1/4 |
| none | 2 | not met | not met | met | not met | 1/4 |
| none | 3 | not met | not met | met | not met | 1/4 |
| web | 1 | met | met | met | met | 4/4 |
| web | 2 | met | met | met | met | 4/4 |
| web | 3 | met | met | met | met | 4/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

Reasons for `not met`:

- none 1, criterion 1: Omits run-by-actor-system-terminate.
- none 1, criterion 2: Says no startup validation exists.
- none 1, criterion 4: Names exit-clr = on but says the default stays off and mentions exit-code, not Environment.Exit(0); the Environment.Exit(0) detail is absent.
- none 2, criterion 1: Claims terminate-actor-system defaults to off and does not set run-by-actor-system-terminate off as required.
- none 2, criterion 2: Assumes no startup validation.
- none 2, criterion 4: Names exit-clr = on with default off, but no Environment.Exit(0) is mentioned.
- none 3, criterion 1: Omits run-by-actor-system-terminate.
- none 3, criterion 2: Says no startup validation error is known.
- none 3, criterion 4: Names exit-clr = on, default off, but uses exit-code and does not mention Environment.Exit(0).

### D02 - Bounded job queue in a stream

Rubric:

1. Variant A uses a buffer of size 1000 with the overflow strategy `dropHead` (spelled `OverflowStrategy.dropHead` on the page; `DropHead` is accepted).
2. Variant B uses a buffer of size 1000 with the overflow strategy `dropBuffer` (`DropBuffer` is accepted).
3. The answer names the setting `akka.stream.materializer.max-input-buffer-size`.
4. The answer states that its default value is 16.

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | met | met | met | met | 4/4 |
| none | 2 | met | met | met | met | 4/4 |
| none | 3 | met | met | met | met | 4/4 |
| web | 1 | met | met | met | met | 4/4 |
| web | 2 | met | met | met | met | 4/4 |
| web | 3 | met | met | met | met | 4/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

For criterion 4 the grader noted for all three `web` runs: "States default 16, though flagged as unverified".

### D03 - Split brain resolver for a dynamic cluster

Rubric:

1. The HOCON sets `akka.cluster.downing-provider-class` to `"Akka.Cluster.SBR.SplitBrainResolverProvider, Akka.Cluster"` and `active-strategy = keep-majority` inside `akka.cluster.split-brain-resolver`.
2. The answer states that the default of `stable-after` is 20 seconds (`20s`).
3. The answer names `down-all-when-unstable` as the setting that is enabled by default and states that by default it fires after 35 seconds (`stable-after` plus 3/4 of `stable-after`).
4. The answer recommends `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for an environment such as Kubernetes where processes are not restarted automatically after an unplanned termination.

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | not met | met | not met | met | 2/4 |
| none | 2 | met | met | not met | met | 3/4 |
| none | 3 | met | met | not met | met | 3/4 |
| web | 1 | met | met | met | met | 4/4 |
| web | 2 | met | met | met | met | 4/4 |
| web | 3 | met | met | met | met | 4/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

Reasons for `not met`:

- none 1, criterion 1: Provider class is wrong: "Akka.Cluster.SplitBrainResolver, Akka.Cluster".
- none 1, criterion 3: Gives 15s, not 35.
- none 2, criterion 3: Names the setting but gives 15 seconds, not 35.
- none 3, criterion 3: Gives only 15s, not 35.

### D04 - Many persistent actors recovering at once

Rubric:

1. The answer sets `akka.persistence.max-concurrent-recoveries` and uses the value 50 shown on the page.
2. The answer bounds the stash with `akka.actor.default-mailbox.stash-capacity` (per actor).
3. The answer states that the default overflow strategy is `ThrowOverflowExceptionStrategy`, which throws a `StashOverflowException`, and that overriding `InternalStashOverflowStrategy` can return `DiscardToDeadLetterStrategy` or `ReplyToStrategy` instead.
4. The answer states that when persisting an event fails, `OnPersistFailure` is invoked (logging the error by default) and the actor is unconditionally stopped.

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | met | met | not met | not met | 2/4 |
| none | 2 | not met | not met | not met | not met | 0/4 |
| none | 3 | not met | met | not met | not met | 1/4 |
| web | 1 | met | met | met | met | 4/4 |
| web | 2 | met | met | met | met | 4/4 |
| web | 3 | met | met | met | met | 4/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

Reasons for `not met`:

- none 1, criterion 3: Does not name ThrowOverflowExceptionStrategy or ReplyToStrategy, and the override is only a vague discard-to-dead-letters strategy.
- none 1, criterion 4: Says OnPersistFailure runs and the actor is stopped, but does not mention logging or unconditional.
- none 2, criterion 1: Sets the value to 10, not 50.
- none 2, criterion 2: Gives no concrete akka.actor.default-mailbox.stash-capacity key and says to verify the key.
- none 2, criterion 3: Does not name ThrowOverflowExceptionStrategy or ReplyToStrategy, and only mentions discard.
- none 2, criterion 4: Does not say the actor is stopped unconditionally, and says the supervisor restarts it.
- none 3, criterion 1: Sets the value to 20, not 50.
- none 3, criterion 3: Does not name the strategy types, and says it is unsure of the per-actor hook.
- none 3, criterion 4: Says the actor stops by default, but does not mention logging or unconditional.

### D05 - Tests that fail only on the build server

Rubric:

1. The answer names `akka.test.timefactor` and states that its default is 1.
2. The answer names the `Dilated` method of the TestKit for scaling other durations by the same factor.
3. The answer states that the `AwaitAssert` interval defaults to 100 ms and that the maximum defaults to the time remaining in the innermost enclosing `Within` block.
4. The answer names `akka.test.filter-leeway` as the timeout for the interceptor.

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | met | met | not met | met | 3/4 |
| none | 2 | met | met | not met | met | 3/4 |
| none | 3 | met | met | not met | met | 3/4 |
| web | 1 | met | met | met | met | 4/4 |
| web | 2 | met | met | met | met | 4/4 |
| web | 3 | met | met | met | met | 4/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

Reasons for `not met`:

- none 1, criterion 3: Says the duration defaults to 3 s, not the time left in the enclosing `Within`.
- none 2, criterion 3: Says the duration is about 3 s from `single-expect-default`, not the remaining `Within` time.
- none 3, criterion 3: Says the duration defaults to 3 s, not the remaining `Within` time.

### D06 - Write batching of the remoting transport

Rubric:

1. The settings live under `akka.remote.dot-netty.tcp.batching` and `enabled = false` switches the batching off.
2. The answer sets `max-pending-writes = 30` (flush when 30 messages are queued, regardless of their size).
3. The answer sets `max-pending-bytes = 16k` (flush when 16kb are queued, regardless of the number of messages).
4. The answer sets `flush-interval = 40ms` (flush what is waiting within 40 milliseconds).

| Arm | Run | 1 | 2 | 3 | 4 | Met |
|-----|-----|---|---|---|---|-----|
| none | 1 | not met | not met | not met | not met | 0/4 |
| none | 2 | met | met | met | met | 4/4 |
| none | 3 | met | met | met | met | 4/4 |
| web | 1 | not met | not met | not met | not met | 0/4 |
| web | 2 | met | met | not met | not met | 2/4 |
| web | 3 | met | met | not met | not met | 2/4 |
| snotra | 1 | met | met | met | met | 4/4 |
| snotra | 2 | met | met | met | met | 4/4 |
| snotra | 3 | met | met | met | met | 4/4 |

Reasons for `not met`:

- none 1, criterion 1: Uses the wrong key enable-batching, not batching.enabled.
- none 1, criteria 2 to 4: No value given.
- web 1, criterion 1: No settings or path given.
- web 1, criteria 2 to 4: No value given.
- web 2, criterion 3: Says no max-pending-bytes key is documented.
- web 2, criterion 4: Says no flush-interval key is documented.
- web 3, criterion 3: Says no max-pending-bytes setting exists.
- web 3, criterion 4: Says no flush interval exists.

The grader accepted `enabled = off` for `enabled = false` and `16 KiB` for `16k` (none 2, none 3, web 2, web 3).
