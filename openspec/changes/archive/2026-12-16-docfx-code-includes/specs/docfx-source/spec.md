## ADDED Requirements

### Requirement: Included code is mirrored
A refresh of a `docfx` source that has a markdown base SHALL fetch every file that a mirrored page names in a code include (`[!code...](path)`), resolving the path against the URL of the page's markdown source, and SHALL cache it below `includes/` of the source. A file SHALL be fetched once per refresh however many pages include it. A path that resolves to another scheme or host than the markdown base SHALL NOT be fetched. At most 500 included files SHALL be mirrored per source. A file that does not exist SHALL be logged and SHALL NOT fail the refresh.

#### Scenario: File above the markdown folder
- **WHEN** the markdown base is `https://raw.example/docs` and the page `articles/streams/basics.md` includes `../../../src/Docs/Sample.cs?name=run`
- **THEN** the refresh fetches `https://raw.example/src/Docs/Sample.cs` and caches it as `includes/src/Docs/Sample.cs`

#### Scenario: Two pages include the same file
- **WHEN** two pages include the same file
- **THEN** the file is requested once

#### Scenario: Other host
- **WHEN** a page includes `https://other.example/secret.conf`
- **THEN** no request is made to `other.example`

### Requirement: Included code is shown in the page
When a page of such a source is read, a code include that stands on a line of its own and whose file is cached SHALL be replaced by a fenced code block holding the part of the file the reference selects: the whole file without a selector, the region named by `?name=` (marked by `#region <name>` and `#endregion`, or by comment lines `<name>` and `</name>`), or the lines named by `#L<start>-L<end>` or `?start=&end=`. Region and tag marker lines SHALL be left out and the indentation common to the selected lines SHALL be removed. The fence SHALL name the language of the include, else the language of the file extension. When the file is not cached or the reference selects nothing, the include SHALL be shown as the one-line reference to the file.

#### Scenario: Named region
- **WHEN** the cached file holds `#region run`, an indented line `void Run() { }` and `#endregion`, and the page includes it with `?name=run` as `code-csharp`
- **THEN** the page shows a `csharp` fence with the line `void Run() { }` without indentation

#### Scenario: Configuration file
- **WHEN** a page includes `reference.conf` without a selector
- **THEN** the page shows the whole file in a `hocon` fence

#### Scenario: Missing file
- **WHEN** the included file was not found at refresh
- **THEN** the page shows `Code sample (csharp): <path>` in its place

#### Scenario: Included code is searchable
- **WHEN** a setting occurs only in an included configuration file
- **THEN** `search_docs` finds the section of the page that includes it
