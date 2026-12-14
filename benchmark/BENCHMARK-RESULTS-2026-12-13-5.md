# snotra Value Benchmark Results - 2026-12-13

Fifth report of the day. Set `docfx` with `sonnet` subjects, tool version `0.1.0-local.20261213b`. The third report of the day (`BENCHMARK-RESULTS-2026-12-13-3.md`) holds the same set and tool version with `haiku` subjects and 3 runs per cell.

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | sonnet |
| Grader model | sonnet |
| Task sets run | docfx |
| Tasks | docfx: 6 |
| Runs per cell | 1 |
| Runs | 18 (0 discarded and repeated, 0 excluded) |

`benchmark/BENCHMARK-PLAN.md` is unchanged from the start of the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e`).

## Verdict - set docfx

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | no measured value | sonnet, 6 tasks, 1 run(s) per cell |
| snotra vs none | adds value | sonnet, 6 tasks, 1 run(s) per cell |

Remarks: `snotra` and `web` both meet every criterion, so the rule falls to tokens, where `web` is lower by 2477 per run; the `sonnet` subjects in the `web` arm fetched the right page directly in 2 to 4 calls, and `none` already meets 20 of 24 criteria.

## Per-arm summary - set docfx

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 20/24 | 83.3% | 53099 | 0.00 | 0 |
| web | 24/24 | 100.0% | 64183 | 2.50 | 11084 |
| snotra | 24/24 | 100.0% | 66660 | 3.00 | 13561 |

Denominators: 24 criteria over 6 runs in every arm. No run has `n/a` tokens or tool calls.

## Per-task results

| Task | Area | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| D01 | shutdown | 4/4, 54994, 0 | 4/4, 64527, 4 | 4/4, 65552, 2 |
| D02 | streams | 4/4, 52563, 0 | 4/4, 63630, 2 | 4/4, 65351, 3 |
| D03 | cluster | 3/4, 52818, 0 | 4/4, 64615, 2 | 4/4, 71810, 5 |
| D04 | persistence | 2/4, 53021, 0 | 4/4, 64149, 2 | 4/4, 66921, 3 |
| D05 | testing | 3/4, 52793, 0 | 4/4, 64248, 2 | 4/4, 66116, 3 |
| D06 | remoting | 4/4, 52406, 0 | 4/4, 63927, 3 | 4/4, 64208, 2 |

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| D01 | web | 1 | tool-call count mismatch: harness 4, list 3 (no `ToolSearch` listed; all listed calls are `WebFetch` on `https://getakka.net`) | recorded, harness value used |
| D02 | web | 1 | tool-call count mismatch: harness 2, list 1 (no `ToolSearch` listed) | recorded, harness value used |
| D06 | web | 1 | tool-call count mismatch: harness 3, list 2 (no `ToolSearch` listed) | recorded, harness value used |

No arm violation, no discarded run, no excluded run.

## Appendix: grader output

Ids mapped back to arms after grading.

### D01

Rubric: 1 `terminate-actor-system = off` and `run-by-actor-system-terminate = off`; 2 the wrong combination raises a `ConfigurationException` at `ActorSystem` startup; 3 `run-by-clr-shutdown-hook = off` (default on); 4 `exit-clr = on` (`Environment.Exit(0)`, default off).

- none: 1 met (both set to off, each marked default on); 2 met (says the combination is unsupported and `ActorSystem.Create` throws a `ConfigurationException`); 3 met; 4 met.
- web: 1 met; 2 met (invalid combination, `ConfigurationException` when the `ActorSystem` is created); 3 met; 4 met.
- snotra: 1 met; 2 met (illegal, raises a `ConfigurationException` at startup); 3 met; 4 met.

### D02

Rubric: 1 buffer 1000 with `dropHead`; 2 buffer 1000 with `dropBuffer`; 3 `akka.stream.materializer.max-input-buffer-size`; 4 default 16.

- none: 1 met; 2 met; 3 met; 4 met.
- web: 1 met; 2 met; 3 met; 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met (says the docs show `= 16` and "by default 16 elements large").

### D03

Rubric: 1 provider class and `active-strategy = keep-majority`; 2 `stable-after` default 20 s; 3 `down-all-when-unstable` on by default, fires after 35 s; 4 recommends `down-all-when-unstable = off` on Kubernetes.

- none: 1 met; 2 met; 3 not met (names the setting as on by default but gives 15 seconds, not 35); 4 met (recommends `off`, though it also offers a longer duration as an alternative).
- web: 1 met; 2 met; 3 met (15 s of instability, about 35 s in total, though it hedges on the figure); 4 met.
- snotra: 1 met; 2 met; 3 met (about 35 seconds, 20 s plus 15 s); 4 met.

### D04

Rubric: 1 `akka.persistence.max-concurrent-recoveries` with 50; 2 `akka.actor.default-mailbox.stash-capacity`; 3 default `ThrowOverflowExceptionStrategy` (`StashOverflowException`), override `InternalStashOverflowStrategy` with `DiscardToDeadLetterStrategy` or `ReplyToStrategy`; 4 `OnPersistFailure` invoked, actor unconditionally stopped.

- none: 1 met; 2 met; 3 not met (names `ThrowExceptionConfigurator` and `StashOverflowException` as the default, never `ThrowOverflowExceptionStrategy` as the default); 4 not met (says the actor is stopped because its state may be inconsistent; does not say "unconditionally").
- web: 1 met; 2 met; 3 met; 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.

### D05

Rubric: 1 `akka.test.timefactor`, default 1; 2 `Dilated`; 3 `AwaitAssert` interval 100 ms, maximum is the time remaining in the innermost enclosing `Within`; 4 `akka.test.filter-leeway`.

- none: 1 met; 2 met; 3 not met (interval 100 ms but says the duration is 3 s from `single-expect-default`; no mention of the enclosing `Within`); 4 met.
- web: 1 met; 2 met; 3 met (the extra unconfirmed fallback remark does not negate it); 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.

### D06

Rubric: 1 settings under `akka.remote.dot-netty.tcp.batching`, `enabled = false` switches it off; 2 `max-pending-writes = 30`; 3 `max-pending-bytes = 16k`; 4 `flush-interval = 40ms`.

- none: 1 met; 2 met; 3 met; 4 met.
- web: 1 met; 2 met; 3 met; 4 met.
- snotra: 1 met; 2 met; 3 met; 4 met.
