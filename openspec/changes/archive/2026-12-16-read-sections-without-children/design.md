## Context

`MarkdownSections.Parse` cuts a page into flat sections at every heading. `TextOf` joins a section with every deeper section after it, and `ExtractMany` skips a requested heading that lies inside an earlier requested one. Five read-only explorations on the transcripts of 55 benchmark runs gave the numbers used here.

Own text against the whole section, in characters: `Picking a Strategy` 4481 of 14021, `Recovery` 920 of 3329, `Optimizing the DotNetty TCP Transport` 1065 of 5521 (both stay whole under the limit chosen below). Parents with less than 150 characters of own text: 6 of 14 in anvil, 72 of 128 in terp, 48 of 239 in akka.

## Goals / Non-Goals

**Goals:**

- A read of a named heading no longer returns large sub-sections nobody asked for.
- An agent can see what was left out and how big it is, and get it with one more call.
- The effect is visible in the answerability evaluation for the `docfx` tasks.

**Non-Goals:**

- No change to `search_docs`, its excerpts or its `Read:` line. Excerpts are a separate change.
- No change to a read without a heading: it returns the whole page.
- No size hint in the `Read:` line.

## Decisions

**A size limit decides, not the mere presence of sub-sections.** A section whose text with all sub-sections is at most 6000 characters (about 1800 tokens) is returned whole, as today. Above that, only its own text is returned. Returning own text for every parent would turn the many terp parents that are a bare heading such as `Methods` into two calls even when everything below them is small. The limit was set with the answerability evaluation: at 4000 the scripted agent lost 7 of 76 facts of T01 to T12 (six of them in T03, where the search hits the title of a page of 4918 characters) for 8800 characters saved; at 6000 the report of T01 to T12 is unchanged and the docfx tasks keep nearly the whole saving (82955 characters against 82423 at 4000 and 108479 before); 8000 and 12000 give 84143 and 84613. Alternative considered: own text plus as many sub-sections as fit a budget. Rejected: which sub-sections arrive would depend on their order, not on what the agent asked for.

**The list names the direct sub-sections with the size of each including its own sub-sections.** That is the size a read of that name returns at most, so the agent can choose. Deeper levels are not listed; they appear when their parent is read.

**Dropping ancestors from the `Read:` line was measured and rejected.** For the split brain task it removes the parent's own text, which holds the provider class and the Kubernetes advice. With this change an ancestor in the line costs only its own text, so the line can stay as it is.

**A named sub-section is always returned, also when its parent is named.** Today it is skipped because the parent contains it. Now the parent may not contain it, so the rule is: a requested section is skipped only when an earlier requested section was returned whole and covers it.

**The docfx tasks get their own fixture and their own evaluation run.** Search statistics are computed over the sources searched; adding akka pages to the anvil and terp fixture would move the ranking of the retrieval evaluation and of T01 to T12. The seven akka pages are loaded as a second fixture and D01 to D06 run against it alone. With seven pages the search is easy, so this part measures what a read returns, not ranking. The site has no `llms.txt`; the fixture's index file is written for the fixture and counted in the whole-page baseline like the others.

## Risks / Trade-offs

- [A fact sits in a sub-section and now needs a second call] → the list names it with its size; the evaluation counts the fact as missing for the scripted agent, which does not follow lists, so the snapshot shows every such case. In the six docfx tasks the explorations found one: `active-strategy = keep-majority`, and `Keep Majority` is itself a search hit there.
- [Agents ignore the list and answer without the sub-section] → only a benchmark run shows it; the change is to be followed by a `docfx` run.
- [The limit is a guess] → it is one constant; the snapshot shows the effect of another value.
