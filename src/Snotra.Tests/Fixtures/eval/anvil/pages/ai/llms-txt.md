---
url: /ai/llms-txt.md
---
# llms.txt

The Anvil documentation is published with a machine-readable `llms.txt` at the site root, following the [llms.txt standard](https://llmstxt.org/).

## What it is

`llms.txt` is a Markdown file at `/llms.txt` that gives AI agents an entry point into the documentation. It contains a structured index of all pages with their titles and URLs. Agents use it to discover what conventions exist and where to find them.

`llms-full.txt` is the companion file at `/llms-full.txt` that contains the full text of every page concatenated into a single file. For small-to-medium doc sites like Anvil, this fits within a single context window and gives the agent complete knowledge of all conventions.

## How agents use it

```
Agent receives a task → "Add a persistent actor"
  → Agent fetches llms-full.txt
  → Finds: Actor Design, Persistence, State Management, Messaging conventions
  → Follows them when writing code
```

## How it's generated

The site uses [`vitepress-plugin-llms`](https://github.com/okineadev/vitepress-plugin-llms) to generate both files automatically at build time. No manual maintenance required.

```ts
// docs/.vitepress/config.mts
import llmstxt from 'vitepress-plugin-llms'

export default defineConfig({
  vite: {
    plugins: [llmstxt()],
  },
})
```

## Pointing an agent at it

For agents that support URL-based context loading:

```
https://anvil.st0o0.net/llms.txt       # Index
https://anvil.st0o0.net/llms-full.txt   # Full content
```

For Claude Code, reference it in `CLAUDE.md`:

```markdown
## Conventions

All .NET projects follow the conventions at https://anvil.st0o0.net
Full convention text: https://anvil.st0o0.net/llms-full.txt
```
