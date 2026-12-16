## 1. Includes

- [x] 1.1 `DocfxCodeIncludes`: files of a page, the part a reference selects (whole file, region by `#region` or comment tags, lines), fence language; tests
- [x] 1.2 `DocfxMarkdown.Convert` inserts the selected code for an include on a line of its own when the file is at hand; tests for the block and for the fallback to the reference line

## 2. Source

- [x] 2.1 `DocfxSource` mirrors the included files after the pages (same host only, once per file, cap of 500) and reads them when a page is read; tests with a file above the markdown folder, a file shared by two pages, a missing file and another host

## 3. Validate

- [x] 3.1 Refresh the real `akka` source with the built tool and read the TestKit configuration page
- [x] 3.2 `dotnet build`, all tests, `dotnet format --verify-no-changes`, `dotnet slopwatch analyze -d . --fail-on warning`
- [x] 3.3 `openspec validate docfx-code-includes --strict`

## Notes

Refresh of `akka` on 2026-12-16 with the built tool: `akka: fetched (111 file(s) updated)`, 0.9 MB in `includes/`. `/articles/configuration/modules/akka.testkit.html` went from 653 characters with two reference lines to 3883 characters with both configuration files; a search for `akka.test filter-leeway default` shows `filter-leeway = 3s` in the excerpt of that page. Sizes of large pages after the change: core configuration 43806 characters, remoting configuration 42184, `receive-actor-api` 47513.
