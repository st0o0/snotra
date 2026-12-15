## Context

The value benchmark is a plan document and a skill; nothing of it is compiled. Two runs with 3 runs per cell (162 subjects, 18 graders) are the evidence for this change. Their reports list every discarded run, every reply-format note and every deviation from the skill.

## Goals / Non-Goals

**Goals:**

- Fewer discarded and excluded runs, so that the arms keep equal denominators.
- A defined reaction to grader anomalies.
- A skill that describes the run as it is carried out, with the tables computed the same way every time.

**Non-Goals:**

- No change to a task, rubric, arm paragraph, metric or the decision rule.
- No change to snotra itself. That the `snotra` arm uses about 1400 tokens more per run than `web` on the `docfx` set is a product question for another change.
- No statistical treatment of the results.

## Decisions

**The new sentence goes into the common subject prompt, not into the arm paragraphs.** The spec requires that the prompts of one task differ only in the arm paragraph. A sentence in the common part keeps that true and treats the arms alike. Alternative considered: relax the arm check so that a refused call is no violation. Rejected: a refused call still costs tokens and shows that the subject left its arm; the rule was introduced on purpose.

**Equivalent spellings are a rule for the grader, not a rewording of rubrics.** The rubric of D06 says `enabled = false`, the page says the same, and an answer with `enabled = off` sets the same value. Adding "(`off` accepted)" to single criteria would touch rubrics because of a result and would miss the next case. One general rule in the plan, repeated in the grader prompt, covers booleans, durations and sizes.

**Uneven grading is recorded, not corrected.** The orchestrator never grades. When two reasons show the same value graded differently, the grades stay and the report states the largest possible effect per arm, so a reader can see whether a verdict depends on it. A line whose reason contradicts its own grade is different: it has no usable grade, so the task is graded once more and the criterion is `not graded` if the contradiction returns.

**Helper scripts read the session transcript.** Answers must reach the grader verbatim, and 54 to 108 answers cannot be copied by hand without errors or cost. The harness already holds each hand-back and each usage record in the session transcript (`~/.claude/projects/<project>/<session>.jsonl`), so the scripts read them there. This ties the scripts to the transcript format of Claude Code; they therefore check what they find (every named subject found, every answer and criterion graded once, usage for every graded run) and print problems instead of guessing, and the skill keeps the manual procedure as the fallback. The scripts are plain Node without dependencies, like the other tooling a Claude Code session has at hand.

**State between the two scripts is one JSON file in the scratchpad.** `grader-prompt.js` draws the random order itself and writes the id map of the task into it; the orchestrator adds the excluded runs and the criteria that were not graded; `report.js` reads it. A repeat is recognised by its name (`bench-<task>-<arm>-<run>-repeat`), so no list of replaced runs is kept.

**Batches follow tasks.** All arms and runs of a task start in one message (9 subjects for 3 runs), two tasks per message at 3 runs, so that a task settles as a whole and its grader can start while later batches run.

## Risks / Trade-offs

- [The transcript format changes] → the scripts report missing subjects or usage and the run continues by hand.
- [The added sentence changes token counts] → it is the same in all arms, so differences between arms are unaffected; the proposal states that absolute token numbers shift.
- [The equivalence rule is read too widely by a grader] → it names the three kinds of value it covers and nothing else.
