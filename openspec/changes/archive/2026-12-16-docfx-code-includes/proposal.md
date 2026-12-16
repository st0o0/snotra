## Why

A DocFX page pulls its code samples and configuration files in from other files of the repository with `[!code-csharp[...](path?name=region)]`. snotra mirrors only the markdown of the page and prints such an include as a one-line reference. In the `akka` source 48 of 141 pages hold 249 includes of 111 files; the configuration reference pages consist of nothing else. The page `/articles/configuration/modules/akka.testkit.html` reads `Code sample: ../../../../src/core/Akka.TestKit/Internal/Reference.conf` and states no value. In the value benchmark of 2026-12-15 two of three runs of D05 read that page for the defaults of `akka.test` and searched again in vain.

## What Changes

- A refresh of a `docfx` source with a markdown base also mirrors the files its pages include, resolved against the URL of the page's markdown source, into `includes/` of the source cache. A file is fetched once however many pages include it. Only files on the host of the markdown base are followed, at most 500 per source.
- A code include that stands on a line of its own is shown as a fenced code block with the part of the file it selects: the whole file, a named region (`?name=`, marked by `#region` or by `// <name>` comment tags) or lines (`#L5-L9`, `?start=&end=`). Region marker lines are dropped and common indentation is removed.
- When the file is not cached, is on another host, or the reference selects nothing, the page keeps the one-line reference as today.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `docfx-source`: included code is mirrored and shown.

## Impact

- `src/Snotra/Parsing/DocfxCodeIncludes.cs` (new), `DocfxMarkdown.cs`, `src/Snotra/Sources/Kinds/Docfx/DocfxSource.cs`, `IncludedFile.cs` (new), tests.
- A refresh of `akka` makes 111 more requests the first time (conditional afterwards) and stores 0.9 MB more.
- Pages grow: the core configuration page is 43806 characters, the remoting one 42184. Search covers the included code, so a setting name finds its line.
- The `html` kind and a `docfx` source without a markdown base are unchanged: their pages come from rendered HTML, which already holds the code.
