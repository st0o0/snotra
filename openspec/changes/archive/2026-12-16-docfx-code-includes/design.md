## Context

`DocfxSource` fetches `toc.json`, then each page's markdown from the configured base (for `akka` the `docs` folder of the repository on raw.githubusercontent.com). `DocfxMarkdown.Convert` runs when a page is read and turns an include into `Code sample (csharp): <path>`. Includes of the akka pages: 235 by region name, 3 by lines, 11 whole files (configuration); 110 of the 111 files lie above the `docs` folder (`../src/...`), so they are below the same host but outside the markdown base.

## Goals / Non-Goals

**Goals:**

- A page read from a mirrored DocFX source shows the code its includes select.
- The search index holds that code.
- No request leaves the host the markdown sources come from.

**Non-Goals:**

- `[!INCLUDE [...](file.md)]` (markdown file includes): none in the akka source; they keep their reference line.
- DocFX options that only affect rendering (`highlight`, `dedent`) and multiple ranges (`range=1-3,6`): a reference with a selector that is not understood keeps its reference line.
- Line numbers, titles or links to the source file in the output.

## Decisions

**Mirror at refresh, insert at read.** The cached page stays the markdown as fetched, and the include file is cached as fetched. Conversion at read time is where DocFX syntax is already handled, and it keeps a re-fetch of one include from rewriting pages. Alternative considered: expanding at refresh and caching the result. Rejected: the page's conditional fetch (ETag) would no longer describe the cached text.

**Includes are found in the cached pages after the pages are synced.** One pass over the pages of the table of contents collects the distinct files; they are synced with the same parallelism and the same conditional fetch as pages, and their outcomes join the refresh summary.

**Same host only, resolved by `Uri`.** The include path is resolved against the page's markdown URL. The result must have the scheme and host of the markdown base; an absolute URL to another host is not fetched. The cache path is `includes` plus the URL path, after `SourceStore.NormalizePagePath` (rejects `..`) and a check for characters that are not safe in a file name.

**Cap of 500 files per source.** The akka source needs 111. The cap bounds what a site with generated includes can make a refresh fetch.

**Only an include on a line of its own becomes a block.** A fenced block cannot stand inside a sentence, a list item or a quote without knowledge of the surrounding indentation. All 249 includes of the akka source stand alone.

**Regions by `#region` and by comment tags.** DocFX accepts both for C#; the comment form (`// <name>`, `# <name>`, `<!-- <name> -->`) also covers other languages. Nested region lines inside the selected part are dropped, as DocFX does.

**No cap on the size of an included file.** The configuration pages are the reference for every default value; cutting them would remove what they are read for. The existing output limit of 50000 characters still applies to a read, and the line-based search excerpt shows the line of a setting without a read.

## Risks / Trade-offs

- [A read of a configuration page costs about 12000 tokens] → the excerpt of `search_docs` shows the matching setting lines; the page is one section, so a heading does not narrow it. Accepted for now, noted as a follow-up: sections for long configuration files.
- [More requests to the host of the sources] → conditional after the first refresh, same parallelism limit as pages.
- [A region name that DocFX resolves by a convention not handled here] → the reference line stays, as before this change.
