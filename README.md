# snotra

Documentation sources for AI agents. Point snotra at a documentation site and it serves that documentation from one local cache through an MCP server with tools to list, search and read pages.

Enforcement of the Anvil conventions (handing the matching page to the agent before it edits code) lives in the Anvil Claude Code plugin, not here.

Sister tool to [akr](https://github.com/st0o0/akr). Named after Snotra, the Norse goddess of wisdom and good conduct.

## Install

```bash
dotnet tool install --global Snotra
```

## Tell a project which sources it uses

Put `.snotra.json` in the repository root:

```json
{
  "sources": [
    { "name": "anvil", "url": "https://anvil.st0o0.net" },
    { "name": "akka", "url": "https://getakka.net", "kind": "docfx", "markdown": "https://raw.githubusercontent.com/akkadotnet/akka.net/dev/docs" },
    { "name": "dotnet", "url": "https://learn.microsoft.com/en-us/dotnet", "kind": "negotiated", "index": "https://learn.microsoft.com/en-us/dotnet/fundamentals/toc.json" },
    { "name": "wiki", "url": "https://en.wikipedia.org", "kind": "html", "pages": ["/wiki/Actor_model", "/wiki/Message_passing"] }
  ]
}
```

| Field | Meaning |
|-------|---------|
| `name`, `url` | Required. Name of the source and its base URL. |
| `description` | Optional one line that says what the source covers. `list_pages` prints it under the source header and the server instructions list it, so an agent knows which source to search and with which vocabulary. |
| `kind` | `llms`, `docfx`, `negotiated` or `html`. Without it snotra probes (below). |
| `markdown` | `docfx` only: base URL of the markdown sources, usually a raw repository. Without it the pages are fetched as HTML and converted. |
| `index` | `negotiated` only: URL of a `toc.json` that lists pages. |
| `pages` | `html` only: page paths or URLs inside the base URL. Replaces the sitemap. |

### Kinds

| Kind | Index | Pages | Mirrored | Searchable |
|------|-------|-------|----------|------------|
| `llms` | `llms.txt` | per-page markdown, else `llms-full.txt` | yes | yes |
| `docfx` | `toc.json`, nested tables of contents followed | markdown from `markdown`, else converted HTML | yes | yes |
| `negotiated` | optional `index` | fetched on first read with `Accept: text/markdown` | no | no |
| `html` | `pages`, else `sitemap.xml` | HTML converted to markdown | yes, capped | yes |

Without `kind`, refresh probes in this order and stores the result in the source's cache: `llms.txt`, `toc.json` (DocFX shape), markdown negotiation on the base URL, `sitemap.xml`. If none works the refresh says what was tried.

Limits:

- `docfx`: the generated API reference (items DocFX produced from code) is not listed. With `markdown`, the files a page pulls in with `[!code...](path)` are mirrored too (same host as `markdown` only, at most 500 per source) and shown as code blocks: whole files, regions named with `?name=` and line ranges.
- `negotiated`: not mirrored and not searchable; `search_docs` names it as skipped. Pages are read by path or by full URL with `read_page`.
- `html`: at most 200 pages per source (`SNOTRA_HTML_PAGE_LIMIT`); the refresh result says how many were left out. `robots.txt` is respected for the user agent `snotra` (else `*`, simple prefix matching, the refresh result counts skipped pages). Responses that are not HTML (PDF, images) are skipped. The same cap and rules apply to a `docfx` source converted from HTML.
- No site that needs a login or renders its content with JavaScript.

Fill the cache once, and whenever you want fresh content:

```bash
snotra refresh
```

Files are kept under `~/.snotra` (override with `SNOTRA_HOME`). Cached files are considered fresh for 24 hours (`SNOTRA_FRESHNESS_HOURS`); after that a refresh uses conditional requests. `SNOTRA_PAGE_PARALLELISM` sets the number of parallel page requests (default 4).

## MCP server

`.mcp.json`:

```json
{
  "mcpServers": {
    "snotra": { "command": "snotra", "args": [], "alwaysLoad": true }
  }
}
```

URLs passed as arguments are added to the project's sources for that run. The server refreshes its sources in the background when it starts.

| Tool | Returns |
|------|---------|
| `list_pages(source?)` | Pages per source with title, path and description |
| `search_docs(query, source?, limit?)` | Best matching sections for a question or keywords, grouped by page: per page the hit headings with excerpts and a ready `read_page` call that reads all of them |
| `read_page(source, path, heading?)` | A whole page, or the sections named in `heading` (several separated by `;`, matched by plain text without markdown marks). A section longer than 6000 characters with its sub-sections is returned without them, followed by their names and sizes; name a sub-section to read it |

All three tools are annotated read-only and idempotent (`read_page` can fetch a page from the site, so it is open-world). Output uses `\n` line endings on every OS. A call without a required argument answers an error that names the missing arguments, for example `search_docs needs the argument 'query'.`

## Build

```powershell
dotnet build src/snotra.slnx
dotnet run --project src/Snotra.Tests/Snotra.Tests.csproj
```

Smoke test of a native publish (`dotnet publish src/Snotra/Snotra.csproj -c Release -r win-x64`), over the MCP stdio protocol; the release workflow runs it for every native package:

```powershell
pwsh scripts/smoke-mcp.ps1 -Executable src/Snotra/bin/Release/net10.0/win-x64/publish/Snotra.exe
```

## License

MIT
