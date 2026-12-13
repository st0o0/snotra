# Retrieval evaluation fixture

Frozen copy of two documentation sources, read by the retrieval evaluation in `Eval/` instead of the
local cache or the network. The evaluation measures ranking, not content freshness.

- Copied on: 2026-12-13
- `anvil/`: https://anvil.st0o0.net (`llms.txt` and the page markdown under `pages/`)
- `terp/`: https://terp.noneedconcept.org (`llms.txt` and the page markdown under `pages/`)

The layout is the one the snotra cache uses: `<source>/llms.txt` and `<source>/pages/<path>`.
Cache metadata (`meta.json`) and `llms-full.txt` are not copied.

## Re-copy

1. Run `snotra refresh` so `~/.snotra/sources` holds current content.
2. Replace `anvil/` with `llms.txt` and `pages/` from `~/.snotra/sources/anvil.st0o0.net/`.
3. Replace `terp/` with `llms.txt` and `pages/` from `~/.snotra/sources/terp.noneedconcept.org/`.
4. Update the copy date above and the expected page counts in `Eval/EvalFixtureTests.cs`.
5. Run the tests, review the diff of the baseline snapshot and approve it. Commit the re-copy on its own.
