## Context

`SectionSearch.Excerpt` flattens the body to one line and takes 200 characters from 60 before the first word that matches the rarest query term. An exploration over the transcripts of 55 benchmark runs suggested that line-aware excerpts would show more of the facts; the figures here come from the evaluation added with this change, not from that simulation.

## Goals / Non-Goals

**Goals:**

- More of the facts a task needs are visible in the search output, at a small cost in size.
- The effect is measured with queries as agents write them, in a test.

**Non-Goals:**

- No change to ranking or to the number of sections returned.
- No attempt to answer from the search alone in every case; `read_page` stays the way to the full text.

## Decisions

**Measure with the agents' own queries.** The scripted agent of the answerability evaluation searches with the whole task prompt, 60 to 100 words. With that query the centred window showed no difference, and nothing can be learned about keyword queries from it. The new measure runs the queries of the first Haiku run of each task (40 queries for 18 tasks) and counts the task's facts in the outputs. The queries are data taken from the benchmark transcripts and are never edited because of a result.

| Variant | Facts visible, docfx (30) | Facts visible, llms (76) | Characters of all outputs |
|---------|---------------------------|--------------------------|---------------------------|
| Window of 200 at the first rarest term (before) | 9 | 27 | 60064 |
| Window of 200 at the densest stretch of terms | 12 | 23 | 61129 |
| Lines, 200 | 11 | 24 | 56140 |
| Lines, 300 (chosen) | 17 | 35 | 68515 |
| Lines, 400 | 18 | 37 | 80266 |

**Lines, not a window.** A fact is usually one line: `stable-after = 20s`, a table row, a call. A window around a term in the prose above it stops short of it. Picking whole lines keeps a value together with its name.

**Value lines count 1.5 times.** A line inside a code fence, a line with `=` and a table row state a value more often than a sentence does. The factor is one constant.

**300 characters.** 200 with lines is no better than before, because two lines rarely fit. 400 adds 3 facts over 300 for another 17% of text.

**The centred window is not kept.** It moved facts in and out without a net gain, so the simpler rule is not replaced by it.

**A sentence in the tool description, no hint line in the result.** The server cannot know what an earlier call returned, and a line in every result would cost more than the 5 strictly unnecessary searches found in 55 runs.

## Risks / Trade-offs

- [An agent answers from a fragment and skips a read it needed] → not measurable without a model; the next benchmark run shows the criteria met. Lines are complete statements, which lowers the risk compared with a cut window.
- [Fragments of code joined with ` ... ` read worse than prose] → pieces stay in page order and whole lines are kept.
- [The agent queries come from one model and one run each] → they are a sample, stated as such in the fixture README; the snapshot shows every task.
