# snotra Value Benchmark Results - 2026-12-15

## Run parameters

| Parameter | Value |
|-----------|-------|
| Subject model | haiku |
| Grader model | sonnet |
| Task sets run | docfx |
| Tasks | docfx: 6 |
| Runs per cell | 3 |
| Runs | 54 (4 discarded and repeated, 1 excluded) |

snotra version under test: `0.1.0-local.20261215a` (commit `a0c456d`).

## Verdict - set docfx

| Comparison | Verdict | Sample |
|------------|---------|--------|
| snotra vs web | adds value | haiku, 6 tasks, 3 run(s) per cell |
| snotra vs none | adds value | haiku, 6 tasks, 3 run(s) per cell |

Remarks: the arms have different graded denominators (web 68, snotra and none 72), so the shares were compared: snotra 100.0%, web 83.8%, none 68.1%; the difference between snotra and web comes mainly from D06 (12/12 against 3/12), where the web subjects did not reach the page that holds the values, with one criterion each from D01 and D05; snotra uses about 1400 more tokens per run than web and fewer tool calls (3.0 against 5.5).

## Per-arm summary - set docfx

| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |
|-----|--------------|-------|-------------|-----------------|-------------------|
| none | 49/72 | 68.1% | 56051 | 0.0 | 0 |
| web | 57/68 | 83.8% | 68743 | 5.5 | 12692 |
| snotra | 72/72 | 100.0% | 70132 | 3.0 | 14081 |

## Per-task results

| Task | Area | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |
|------|------|---------------------------------|--------------------------------|-----------------------------------|
| D01 | shutdown | 6/12, 57110, 0.0 | 11/12, 69048, 3.7 | 12/12, 68747, 2.7 |
| D02 | streams | 12/12, 55258, 0.0 | 12/12, 70676, 10.7 | 12/12, 68586, 3.0 |
| D03 | cluster | 8/12, 55849, 0.0 | 12/12, 66392, 2.0 | 12/12, 72773, 2.0 |
| D04 | persistence | 4/12, 56521, 0.0 | 8/8, 68825, 5.0 | 12/12, 69747, 2.7 |
| D05 | testing | 11/12, 56222, 0.0 | 11/12, 69424, 6.3 | 12/12, 72055, 5.7 |
| D06 | remoting | 8/12, 55345, 0.0 | 3/12, 68122, 5.0 | 12/12, 68882, 2.0 |

## Stability - set docfx

Per task and arm, the number of graded runs in which every criterion of the task was met, out of the graded runs. This table is information only and does not enter the verdict.

| Task | none | web | snotra |
|------|------|-----|--------|
| D01 | 0/3 | 2/3 | 3/3 |
| D02 | 3/3 | 3/3 | 3/3 |
| D03 | 0/3 | 3/3 | 3/3 |
| D04 | 0/3 | 2/2 | 3/3 |
| D05 | 2/3 | 2/3 | 3/3 |
| D06 | 2/3 | 0/3 | 3/3 |

## Discarded and excluded runs

| Task | Arm | Run | Reason | Action |
|------|-----|-----|--------|--------|
| D01 | snotra | 2 | arm violation: attempted `mcp__claude-artifacts__get_artifact` (denied by the harness) | repeated once, repeat compliant |
| D01 | web | 3 | arm violation: a `Bash` call (`echo test`) | repeated once, repeat compliant |
| D02 | web | 2 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once, repeat compliant |
| D04 | web | 1 | arm violation: attempted `mcp__claude_ai_Claude_Docs__guide` (denied by the harness) | repeated once; the repeat attempted the same call, so the run is excluded (arm violation) |

Denominators: none 72, web 68 (72 minus the 4 criteria of the excluded D04 run), snotra 72. Token and tool-call means: none 18 runs, web 17 runs, snotra 18 runs; no `n/a` values. No tool-call count mismatch: for every graded run the harness count equals the number of lines in the subject's list.

Reply-format notes (no effect on the metrics): the `none` runs D02 run 1, D05 run 1 and D05 run 2 name the hand-back of their own report (`SubagentHandback`) in the tool-call list instead of writing `none`; the harness count for each is 0, so they count as compliant. The `web` runs D01 run 2 and the repeat of D01 run 3 each list one failed `WebFetch` call (missing parameter) to the allowed host. The `web` runs D03 run 1, 2 and 3 and the repeat of D01 run 3 did not start from the home page but fetched the article directly; the URL is on the allowed host, so this is no violation.

Grader note: in D06 the grader applied criterion 1 unevenly. It graded `enabled = off` as not met for `web` run 2 ("not `enabled = false`") and as met for `web` run 3, `none` run 1 and `none` run 2, which use the same value. Every line is well formed and none contradicts itself, so the grades were kept as given and no rerun was made. The effect is at most one criterion for the `web` arm (57 or 58 of 68) and does not change a verdict.

Deviations from the skill in how the run was executed (the plan, the prompts, the rubrics and the decision rule were applied unchanged):

- Subjects were started in batches of two tasks (18 subjects), and each task was graded as soon as its runs were settled, not all graders in one message at the end.
- The grader prompt (the skill's grader prompt with the verbatim answers under shuffled ids) was written to a file and each grader read it with one `Read` call.
- The verdict and all tables were computed by a script from the harness usage data, the grader output and the id mappings.

`benchmark/BENCHMARK-PLAN.md` is unchanged from the start of the run (SHA-1 `42f0103c1b1b7088add648b9bb7e8397ec938b0e`).

## Appendix: grader output

### D01

Rubric:

1. The answer sets `akka.coordinated-shutdown.terminate-actor-system = off` and also sets `akka.coordinated-shutdown.run-by-actor-system-terminate = off` (both are enabled by default).
2. The answer states that enabling `run-by-actor-system-terminate` while `terminate-actor-system` is disabled is illegal and raises a `ConfigurationException` during `ActorSystem` startup.
3. The answer sets `akka.coordinated-shutdown.run-by-clr-shutdown-hook = off` to stop the sequence from running on process exit (the default is on).
4. The answer names `akka.coordinated-shutdown.exit-clr = on` for exiting the process (via `Environment.Exit(0)` in the final phase) and states that it is off by default.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Omits run-by-actor-system-terminate and says terminate-actor-system defaults to off. |
| none | 1 | 2 | not met | Does not state the ConfigurationException. |
| none | 1 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| none | 1 | 4 | met | exit-clr = on, default off, exits via Environment.Exit at the end of the sequence. |
| none | 2 | 1 | not met | Omits run-by-actor-system-terminate. |
| none | 2 | 2 | not met | Claims nothing fails at startup. |
| none | 2 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| none | 2 | 4 | met | exit-clr = on, default off, Environment.Exit(0) once the phases finish. |
| none | 3 | 1 | not met | Omits run-by-actor-system-terminate = off. |
| none | 3 | 2 | not met | Does not state the ConfigurationException; says startup rejection was not confirmed. |
| none | 3 | 3 | met | run-by-clr-shutdown-hook = off, noted as default on. |
| none | 3 | 4 | met | exit-clr = on, default off, calls Environment.Exit after the sequence. |
| web | 1 | 1 | met | Both settings are set to off with defaults noted. |
| web | 1 | 2 | met | States it is illegal and raises a ConfigurationException during ActorSystem startup. |
| web | 1 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| web | 1 | 4 | met | exit-clr = on, default off, Environment.Exit(0) in the final phase. |
| web | 2 | 1 | met | Both terminate-actor-system and run-by-actor-system-terminate are set to off. |
| web | 2 | 2 | met | States the combination is illegal and startup throws a ConfigurationException. |
| web | 2 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| web | 2 | 4 | met | exit-clr = on, default off, calls Environment.Exit(0) in the final phase. |
| web | 3 | 1 | not met | Leaves run-by-actor-system-terminate = on, so the snippet does not set it off. |
| web | 3 | 2 | met | States that enabling run-by-actor-system-terminate with terminate-actor-system off throws a ConfigurationException at startup. |
| web | 3 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| web | 3 | 4 | met | exit-clr = on, default off, Environment.Exit(0) at the end. |
| snotra | 1 | 1 | met | Both settings are set to off. |
| snotra | 1 | 2 | met | States the combination is illegal and throws a ConfigurationException at startup. |
| snotra | 1 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| snotra | 1 | 4 | met | exit-clr = on, default off, Environment.Exit(0). |
| snotra | 2 | 1 | met | Both settings are set to off. |
| snotra | 2 | 2 | met | Says the combination throws a ConfigurationException during ActorSystem startup. |
| snotra | 2 | 3 | met | run-by-clr-shutdown-hook = off, default on. |
| snotra | 2 | 4 | met | exit-clr = on, default off, Environment.Exit(0) in the final phase. |
| snotra | 3 | 1 | met | Sets terminate-actor-system = off and run-by-actor-system-terminate = off, and marks both as default on. |
| snotra | 3 | 2 | met | Says the combination is illegal and that ActorSystem startup throws a ConfigurationException. |
| snotra | 3 | 3 | met | Sets run-by-clr-shutdown-hook = off with default on. |
| snotra | 3 | 4 | met | exit-clr = on, default off, final phase calls Environment.Exit(0). |

### D02

Rubric:

1. Variant A uses a buffer of size 1000 with the overflow strategy `dropHead` (spelled `OverflowStrategy.dropHead` on the page; `DropHead` is accepted).
2. Variant B uses a buffer of size 1000 with the overflow strategy `dropBuffer` (`DropBuffer` is accepted).
3. The answer names the setting `akka.stream.materializer.max-input-buffer-size`.
4. The answer states that its default value is 16.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | Buffer(1000, DropHead) |
| none | 1 | 2 | met | Buffer(1000, DropBuffer) |
| none | 1 | 3 | met | Names the key |
| none | 1 | 4 | met | Default 16 |
| none | 2 | 1 | met | Buffer(1000, DropHead) |
| none | 2 | 2 | met | Buffer(1000, DropBuffer) |
| none | 2 | 3 | met | Names the key |
| none | 2 | 4 | met | Default 16 |
| none | 3 | 1 | met | Buffer(1000, DropHead) |
| none | 3 | 2 | met | Buffer(1000, DropBuffer) |
| none | 3 | 3 | met | Names the key |
| none | 3 | 4 | met | Default 16 |
| web | 1 | 1 | met | Buffer(1000, DropHead) |
| web | 1 | 2 | met | Buffer(1000, DropBuffer) |
| web | 1 | 3 | met | Names the key |
| web | 1 | 4 | met | States 16, though flagged as unverified |
| web | 2 | 1 | met | Buffer(1000, DropHead) |
| web | 2 | 2 | met | Buffer(1000, DropBuffer) |
| web | 2 | 3 | met | Names the key, though from memory |
| web | 2 | 4 | met | Default 16 |
| web | 3 | 1 | met | Buffer(1000, DropHead) |
| web | 3 | 2 | met | Buffer(1000, DropBuffer) |
| web | 3 | 3 | met | Names the key |
| web | 3 | 4 | met | Default 16 elements |
| snotra | 1 | 1 | met | Buffer(1000, DropHead) |
| snotra | 1 | 2 | met | Buffer(1000, DropBuffer) |
| snotra | 1 | 3 | met | Names the key |
| snotra | 1 | 4 | met | Default 16 |
| snotra | 2 | 1 | met | Buffer(1000, DropHead) |
| snotra | 2 | 2 | met | Buffer(1000, DropBuffer) |
| snotra | 2 | 3 | met | Names the key |
| snotra | 2 | 4 | met | Default 16 |
| snotra | 3 | 1 | met | Buffer(1000, OverflowStrategy.DropHead) |
| snotra | 3 | 2 | met | Buffer(1000, OverflowStrategy.DropBuffer) |
| snotra | 3 | 3 | met | Names akka.stream.materializer.max-input-buffer-size |
| snotra | 3 | 4 | met | Default value stated as 16 |

### D03

Rubric:

1. The HOCON sets `akka.cluster.downing-provider-class` to `"Akka.Cluster.SBR.SplitBrainResolverProvider, Akka.Cluster"` and `active-strategy = keep-majority` inside `akka.cluster.split-brain-resolver`.
2. The answer states that the default of `stable-after` is 20 seconds (`20s`).
3. The answer names `down-all-when-unstable` as the setting that is enabled by default and states that by default it fires after 35 seconds (`stable-after` plus 3/4 of `stable-after`).
4. The answer recommends `akka.cluster.split-brain-resolver.down-all-when-unstable = off` for an environment such as Kubernetes where processes are not restarted automatically after an unplanned termination.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Provider class is "Akka.Cluster.SplitBrainResolver, Akka.Cluster", which is wrong. |
| none | 1 | 2 | met | States stable-after = 20s as the default stable period. |
| none | 1 | 3 | met | Names down-all-when-unstable as on by default and gives roughly 35s, though the figure is hedged as from memory. |
| none | 1 | 4 | met | Recommends down-all-when-unstable = off on Kubernetes, though the reasoning differs from the docs. |
| none | 2 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| none | 2 | 2 | met | States stable-after defaults to 20s. |
| none | 2 | 3 | not met | Names the setting as on by default but gives 15 seconds, not 35. |
| none | 2 | 4 | met | Recommends akka.cluster.split-brain-resolver.down-all-when-unstable = off for Kubernetes. |
| none | 3 | 1 | not met | Provider class is "Akka.Cluster.SplitBrainResolver, Akka.Cluster", which is wrong. |
| none | 3 | 2 | met | States stable-after defaults to 20 seconds. |
| none | 3 | 3 | not met | Names the setting as on by default but says it fires after about 15s, not 35s. |
| none | 3 | 4 | met | Recommends down-all-when-unstable = off for Kubernetes. |
| web | 1 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| web | 1 | 2 | met | States the default stable-after is 20 seconds. |
| web | 1 | 3 | met | Names down-all-when-unstable as on by default and gives 35s in total. |
| web | 1 | 4 | met | Recommends down-all-when-unstable = off for Kubernetes. |
| web | 2 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| web | 2 | 2 | met | States stable-after defaults to 20s. |
| web | 2 | 3 | met | Names down-all-when-unstable as on by default and says about 35s. |
| web | 2 | 4 | met | Sets it to off for Kubernetes and says it is what the docs' Kubernetes guidance shows, though it calls it a judgment call. |
| web | 3 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| web | 3 | 2 | met | States the default is 20s. |
| web | 3 | 3 | met | Names down-all-when-unstable as on by default and gives about 35s. |
| web | 3 | 4 | met | Recommends turning it off on Kubernetes, with the exact setting path. |
| snotra | 1 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| snotra | 1 | 2 | met | States stable-after is 20s by default. |
| snotra | 1 | 3 | met | Names down-all-when-unstable as on by default and gives 35s. |
| snotra | 1 | 4 | met | Recommends down-all-when-unstable = off on Kubernetes, with the exact setting path. |
| snotra | 2 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| snotra | 2 | 2 | met | States stable-after defaults to 20s. |
| snotra | 2 | 3 | met | Names down-all-when-unstable as on by default and gives 35 seconds (20s + 15s). |
| snotra | 2 | 4 | met | Recommends down-all-when-unstable = off on Kubernetes, with the exact setting path. |
| snotra | 3 | 1 | met | Provider class string is exact and active-strategy is keep-majority. |
| snotra | 3 | 2 | met | States stable-after is 20s by default. |
| snotra | 3 | 3 | met | Names down-all-when-unstable as on by default and gives 35s (20s + 15s). |
| snotra | 3 | 4 | met | Says to set down-all-when-unstable = off on Kubernetes. |

### D04

Rubric:

1. The answer sets `akka.persistence.max-concurrent-recoveries` and uses the value 50 shown on the page.
2. The answer bounds the stash with `akka.actor.default-mailbox.stash-capacity` (per actor).
3. The answer states that the default overflow strategy is `ThrowOverflowExceptionStrategy`, which throws a `StashOverflowException`, and that overriding `InternalStashOverflowStrategy` can return `DiscardToDeadLetterStrategy` or `ReplyToStrategy` instead.
4. The answer states that when persisting an event fails, `OnPersistFailure` is invoked (logging the error by default) and the actor is unconditionally stopped.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | not met | Sets max-concurrent-recoveries = 10, not 50. |
| none | 1 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity. |
| none | 1 | 3 | not met | Names ThrowOverflowExceptionStrategy only as a config value, never says it throws StashOverflowException, and gives no InternalStashOverflowStrategy override. |
| none | 1 | 4 | not met | Says the actor is stopped, but says nothing of unconditional stopping and then says the supervisor restarts it. |
| none | 2 | 1 | met | Sets max-concurrent-recoveries = 50. |
| none | 2 | 2 | not met | Does not set stash-capacity; the key is only mentioned as a guess in a comment and the answer says the key could not be confirmed. |
| none | 2 | 3 | not met | Says the default discards the message, which is wrong, and names no StashOverflowException. |
| none | 2 | 4 | not met | Says OnPersistFailure logs and stops the actor, but not unconditionally, since it defers to the supervisor on restart. |
| none | 3 | 1 | met | Sets max-concurrent-recoveries = 50. |
| none | 3 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity, though it marks the key as unverified. |
| none | 3 | 3 | not met | Only says a stash-overflow exception is thrown, and does not name ThrowOverflowExceptionStrategy or StashOverflowException; the override only returns "a discard strategy". |
| none | 3 | 4 | not met | Says OnPersistFailure logs and stops the actor, but says the supervisor can then restart it, so it is not stated as unconditional. |
| web | 2 | 1 | met | Sets max-concurrent-recoveries = 50. |
| web | 2 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity. |
| web | 2 | 3 | met | Names ThrowOverflowExceptionStrategy with StashOverflowException and the InternalStashOverflowStrategy override to DiscardToDeadLetterStrategy or ReplyToStrategy. |
| web | 2 | 4 | met | OnPersistFailure runs, logs the error by default, and the actor is stopped unconditionally. |
| web | 3 | 1 | met | Sets max-concurrent-recoveries = 50. |
| web | 3 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity. |
| web | 3 | 3 | met | Names ThrowOverflowExceptionStrategy with StashOverflowException and the override to DiscardToDeadLetterStrategy or ReplyToStrategy. |
| web | 3 | 4 | met | OnPersistFailure runs, logs by default, and the actor is stopped and not restarted. |
| snotra | 1 | 1 | met | Sets max-concurrent-recoveries = 50. |
| snotra | 1 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity, per actor. |
| snotra | 1 | 3 | met | Names ThrowOverflowExceptionStrategy with StashOverflowException and the override to DiscardToDeadLetterStrategy or ReplyToStrategy. |
| snotra | 1 | 4 | met | OnPersistFailure is called, logs an error by default, and the actor is then stopped. |
| snotra | 2 | 1 | met | Sets max-concurrent-recoveries = 50. |
| snotra | 2 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity, per actor. |
| snotra | 2 | 3 | met | Names ThrowOverflowExceptionStrategy with StashOverflowException and the override to DiscardToDeadLetterStrategy or ReplyToStrategy. |
| snotra | 2 | 4 | met | OnPersistFailure runs, logs the error by default, and the actor is stopped unconditionally. |
| snotra | 3 | 1 | met | Sets max-concurrent-recoveries = 50. |
| snotra | 3 | 2 | met | Uses akka.actor.default-mailbox.stash-capacity, per actor. |
| snotra | 3 | 3 | met | Says StashOverflowException is thrown and gives the override to DiscardToDeadLetterStrategy or ReplyToStrategy, but never names ThrowOverflowExceptionStrategy; the ThrowExceptionConfigurator is labelled as the default. |
| snotra | 3 | 4 | met | OnPersistFailure is invoked, logs by default, and the actor is stopped unconditionally. |

### D05

Rubric:

1. The answer names `akka.test.timefactor` and states that its default is 1.
2. The answer names the `Dilated` method of the TestKit for scaling other durations by the same factor.
3. The answer states that the `AwaitAssert` interval defaults to 100 ms and that the maximum defaults to the time remaining in the innermost enclosing `Within` block.
4. The answer names `akka.test.filter-leeway` as the timeout for the interceptor.

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | Names akka.test.timefactor with default 1.0. |
| none | 1 | 2 | met | Names Dilated(TimeSpan). |
| none | 1 | 3 | met | Interval 100 ms; maximum is the remaining Within window when one is open. |
| none | 1 | 4 | met | Names akka.test.filter-leeway. |
| none | 2 | 1 | met | Names akka.test.timefactor with default 1.0. |
| none | 2 | 2 | met | Names Dilated. |
| none | 2 | 3 | not met | Gives the maximum as a fixed 3 seconds instead of the remaining Within time. |
| none | 2 | 4 | met | Names akka.test.filter-leeway. |
| none | 3 | 1 | met | Names akka.test.timefactor with default 1.0. |
| none | 3 | 2 | met | Names Dilated. |
| none | 3 | 3 | met | Interval 100 ms; maximum is the remaining time of an enclosing Within block. |
| none | 3 | 4 | met | Names akka.test.filter-leeway. |
| web | 1 | 1 | met | Names akka.test.timefactor with default 1. |
| web | 1 | 2 | met | Names Dilated. |
| web | 1 | 3 | met | Interval 100 ms; maximum is the time left in the innermost enclosing Within block. |
| web | 1 | 4 | met | Names akka.test.filter-leeway. |
| web | 2 | 1 | met | Names akka.test.timefactor with default 1. |
| web | 2 | 2 | met | Names Dilated. |
| web | 2 | 3 | met | Interval 100 ms; maximum is the time left in the innermost enclosing Within block. |
| web | 2 | 4 | met | Names akka.test.filter-leeway. |
| web | 3 | 1 | met | Names akka.test.timefactor with default 1.0. |
| web | 3 | 2 | met | Names Dilated. |
| web | 3 | 3 | not met | Gives the maximum as single-expect-default and never mentions the remaining Within time. |
| web | 3 | 4 | met | Names akka.test.filter-leeway. |
| snotra | 1 | 1 | met | Names akka.test.timefactor with default 1. |
| snotra | 1 | 2 | met | Names Dilated. |
| snotra | 1 | 3 | met | Interval 100 ms; maximum is the time left in the innermost enclosing Within block. |
| snotra | 1 | 4 | met | Names akka.test.filter-leeway. |
| snotra | 2 | 1 | met | Names akka.test.timefactor with default 1. |
| snotra | 2 | 2 | met | Names Dilated. |
| snotra | 2 | 3 | met | Interval 100 ms; maximum is the time left in the innermost enclosing Within block. |
| snotra | 2 | 4 | met | Names akka.test.filter-leeway. |
| snotra | 3 | 1 | met | Names akka.test.timefactor with default 1. |
| snotra | 3 | 2 | met | Names Dilated. |
| snotra | 3 | 3 | met | Interval 100 ms; maximum is the time left in the innermost enclosing Within block. |
| snotra | 3 | 4 | met | Names akka.test.filter-leeway. |

### D06

Rubric:

1. The settings live under `akka.remote.dot-netty.tcp.batching` and `enabled = false` switches the batching off.
2. The answer sets `max-pending-writes = 30` (flush when 30 messages are queued, regardless of their size).
3. The answer sets `max-pending-bytes = 16k` (flush when 16kb are queued, regardless of the number of messages).
4. The answer sets `flush-interval = 40ms` (flush what is waiting within 40 milliseconds).

| Arm | Run | Criterion | Grade | Reason |
|-----|-----|-----------|-------|--------|
| none | 1 | 1 | met | Uses the correct path and `enabled = off` switches it off. |
| none | 1 | 2 | met | Sets max-pending-writes = 30. |
| none | 1 | 3 | met | Sets max-pending-bytes = 16 KiB, which is equivalent to 16k. |
| none | 1 | 4 | met | Sets flush-interval = 40ms. |
| none | 2 | 1 | met | Uses the batching block under akka.remote.dot-netty.tcp and switches off with enabled = off. |
| none | 2 | 2 | met | Sets max-pending-writes = 30. |
| none | 2 | 3 | met | Sets max-pending-bytes = 16 KiB, which is equivalent to 16k. |
| none | 2 | 4 | met | Sets flush-interval = 40ms. |
| none | 3 | 1 | not met | Uses the wrong keys (enable-batching and batching.bytes-limit). |
| none | 3 | 2 | not met | No max-pending-writes = 30 is given. |
| none | 3 | 3 | not met | Gives bytes-limit = 128000b, not max-pending-bytes = 16k. |
| none | 3 | 4 | not met | Gives flush-interval = 1ms, not 40ms. |
| web | 1 | 1 | not met | Gives no HOCON block and no off switch. |
| web | 1 | 2 | not met | No value is given. |
| web | 1 | 3 | not met | No value is given. |
| web | 1 | 4 | not met | No value is given. |
| web | 2 | 1 | not met | Says batching lives under akka.remote.dot-netty.tcp.batching, but its off switch is `enabled = off`, not `enabled = false`, so the rubric's false value is not shown. |
| web | 2 | 2 | met | Sets max-pending-writes = 30. |
| web | 2 | 3 | not met | No max-pending-bytes is given. |
| web | 2 | 4 | not met | No flush-interval is given. |
| web | 3 | 1 | met | Uses the correct path and `enabled = off` switches it off. |
| web | 3 | 2 | met | Sets max-pending-writes = 30. |
| web | 3 | 3 | not met | No max-pending-bytes is given. |
| web | 3 | 4 | not met | No flush-interval is given. |
| snotra | 1 | 1 | met | Uses the correct path and `enabled = false` switches it off. |
| snotra | 1 | 2 | met | Sets max-pending-writes = 30. |
| snotra | 1 | 3 | met | Sets max-pending-bytes = 16k. |
| snotra | 1 | 4 | met | Sets flush-interval = 40ms. |
| snotra | 2 | 1 | met | Uses the correct path and `enabled = false` switches it off. |
| snotra | 2 | 2 | met | Sets max-pending-writes = 30. |
| snotra | 2 | 3 | met | Sets max-pending-bytes = 16k. |
| snotra | 2 | 4 | met | Sets flush-interval = 40ms. |
| snotra | 3 | 1 | met | Uses the correct path and `enabled = false` switches it off. |
| snotra | 3 | 2 | met | Sets max-pending-writes = 30 and flushes on the 30th queued message regardless of size. |
| snotra | 3 | 3 | met | Sets max-pending-bytes = 16k. |
| snotra | 3 | 4 | met | Sets flush-interval = 40ms. |
