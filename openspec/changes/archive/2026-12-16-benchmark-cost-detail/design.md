## Context

The figures come from a read-only analysis of the subagent transcripts of the run of 2026-12-15. The harness total equals the context of the last call plus its output for all 54 subjects. The step after the first tool call is 10779 to 11300 tokens in the `web` arm and holds the listing of agent types and the instructions of every connected MCP server.

## Goals / Non-Goals

**Goals:**

- A reader of a report can tell the cost of documentation access from the fixed overhead.
- The cost of many model calls is visible next to the single total.

**Non-Goals:**

- No change to the decision rule. It uses mean tokens only when both arms meet the same criteria, and the step is nearly the same in both arms.
- No billed-cost figure. It needs price ratios and depends on the cache state of each run.
- No subtraction of the step from a column. Its size depends on the MCP servers of the machine that runs the benchmark.

## Decisions

**Explain, do not correct.** The step is stated in the plan with the setup it was measured in. Existing columns keep their meaning so that reports from different days can be compared.

**Tokens processed as the second cost figure.** The sum of context and output over all calls of a run is what the run costs before prompt caching and grows with every extra call, which the last-call total hides. It needs no price assumption.

**The table is optional.** It depends on the transcripts of the subjects, which the harness keeps in a folder next to the session transcript. When the folder is not given the report says so; nothing else changes.

## Risks / Trade-offs

- [The transcript layout changes] → `report.js` reports a missing transcript or missing usage as a problem and the table is left out.
- [The note in the plan ages when the harness changes] → it names the date and the setup of the measurement.
