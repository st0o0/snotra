## Context

`PageGrouping.Group` keeps pages in the order of their best hit. `search_docs` returns 5 sections by default. The answerability eval reads the hit sections of the first 2 pages.

## Goals / Non-Goals

**Goals:** more facts reach an agent after one search, without changing the section ranking.

**Non-Goals:** changes to scoring, tokenising or stop words; a new output format.

## Decisions

- **Page order by summed hit score.** A page with three hits answers more of a question than a page with one hit that scores a little higher. Sections inside a page keep rank order. Ties keep the order of the best hit, because the sort is stable over rank-ordered groups.
- **Default limit 6.** Measured with the new page order: limit 5 gives 57 facts at ratio 0.50, 6 gives 63 at 0.57, 8 gives 66 at 0.72, 10 gives 66 at 0.79. 6 is the last step that adds facts cheaply.
- **Floors follow the measurement:** facts share 0.825, answerable tasks 8.

## Risks / Trade-offs

- A page with many weak hits can now precede a page with the one exact hit → the sections inside the result are unchanged, only the block order moves; with the default limit a result has at most 6 bullets.
- Slightly longer search output → one more bullet of about 250 characters.
