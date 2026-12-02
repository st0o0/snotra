# snotra end-to-end test plan

Proves the installed tool against a real Claude Code session. First run: 2026-12-02.

## Setup

1. Pack and install to a scratch tool path:
   ```powershell
   dotnet pack src/Snotra/Snotra.csproj -c Release -p:PublishAot=false -o <scratch>/pkg
   dotnet tool install Snotra --tool-path <scratch>/tools --add-source <scratch>/pkg --version <version>
   ```
2. Serve a documentation site that has `llms.txt`, `llms-full.txt` and per-page markdown on localhost, for example the Anvil site content.
3. Create a scratch git repository with a `.snotra.json` naming the local site as source `anvil`.
4. Set `SNOTRA_HOME` to a scratch folder for the whole run.

## Steps

| # | Action | Expected |
|---|--------|----------|
| 1 | `snotra refresh` | `anvil: fetched (N file(s) updated)` |
| 2 | `snotra refresh` again | `anvil: unchanged (cache is fresh)`, no request reaches the server |
| 3 | `claude -p --mcp-config` with snotra as MCP server: ask to list the pages, search for calling an actor from a stream, and read only the best section | `list_pages`, `search_docs` and `read_page` are called without error; the answer names `/akka/streams.md` and the Ask stage rule |

## Source kinds (run 2026-12-02)

Same setup, but a scratch `SNOTRA_HOME` and a `.snotra.json` in a scratch folder with these sources. The server is driven over stdio (`initialize`, then `tools/call`).

```json
{ "sources": [
  { "name": "htmx", "url": "https://htmx.org" },
  { "name": "wiki", "url": "https://en.wikipedia.org", "kind": "html", "pages": ["/wiki/Actor_model", "/wiki/Message_passing", "/wiki/Erlang_(programming_language)"] },
  { "name": "akka", "url": "https://getakka.net" },
  { "name": "dotnet", "url": "https://learn.microsoft.com/en-us/dotnet", "kind": "negotiated", "index": "https://learn.microsoft.com/en-us/dotnet/fundamentals/toc.json" }
] }
```

| # | Action | Expected | Result |
|---|--------|----------|--------|
| 4 | `snotra refresh`, `htmx` has no `kind`, no `llms.txt`, no `toc.json`, no markdown negotiation, but a `sitemap.xml` | probing ends at kind `html`; `htmx: fetched (190 file(s) updated)` | 188 pages, robots.txt, sitemap.xml |
| 5 | `wiki` with an explicit `pages` list | exactly 3 pages plus robots.txt, no sitemap request | `fetched (4 file(s) updated)` |
| 6 | `akka` without `kind` and `markdown` | probing finds `docfx` (`toc.json`), pages are fetched as HTML and converted, at most 200 | 141 pages listed, cap not reached, `fetched (145 file(s) updated)` |
| 7 | `dotnet` (`negotiated`) refresh | only the index is fetched | `fetched (1 file(s) updated)` |
| 8 | `list_pages` for `wiki`, `htmx`, `akka` | titles come from the converted first heading | wiki 3 pages (`Actor model - Wikipedia`), htmx 188, akka 141 |
| 9 | `search_docs` per mirrored source | a hit with source, path and heading | `[akka] /articles/concepts/supervision.html - One-For-One Strategy vs. All-For-One Strategy` |
| 10 | `read_page(wiki, /wiki/Actor_model, heading=History)` | the section as markdown with absolute links | starts `## History`, `Main article: [History of the Actor model](https://en.wikipedia.org/wiki/History_of_the_Actor_model)` |
| 11 | `read_page(dotnet, <full URL>)` then `search_docs` | page fetched as markdown; search names the source it skipped | `# C# documentation ...`; `Not searched: dotnet (kind negotiated ...)` |

To see the page cap, set `SNOTRA_HTML_PAGE_LIMIT=50` before step 6: the refresh result then ends with `91 page(s) left out by the limit of 50`.
