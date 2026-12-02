# source-cache Specification

## Purpose
Fetch, store and refresh the files of a source on disk.
## Requirements
### Requirement: Source files are cached per host
The system SHALL store each source under `<cache root>/sources/<host>/` (cache root `~/.snotra`, or `SNOTRA_HOME`) with the files its source kind needs, fetched pages under `pages/`, and a metadata file `meta.json` holding the ETag and fetch time of each file. Which files a source needs is decided by its kind; the store itself knows no file names.

#### Scenario: First fetch
- **WHEN** a source is refreshed and nothing is cached
- **THEN** the files of its kind are stored and metadata records their ETags and the current time

### Requirement: Refresh is conditional and time-bound
The system SHALL treat cached files younger than the freshness window (24 hours, `SNOTRA_FRESHNESS_HOURS`) as fresh and SHALL use conditional requests when refreshing older ones.

#### Scenario: Fresh cache
- **WHEN** a refresh is requested 2 hours after the last fetch
- **THEN** no HTTP request is made

#### Scenario: Unchanged on the server
- **WHEN** a refresh is requested after 30 hours and the server answers 304
- **THEN** the cached file is kept and only its fetch time is updated

#### Scenario: Changed on the server
- **WHEN** a refresh is requested after 30 hours and the server answers 200 with a new ETag
- **THEN** the file and its metadata are replaced

#### Scenario: Server unreachable
- **WHEN** a refresh fails with a network error and a cached copy exists
- **THEN** the cached copy stays in use and the failure is logged

### Requirement: The llms kind resolves page text from the best available form
For a source of kind `llms` the system SHALL return a page from its per-page markdown file when the site serves one and SHALL otherwise cut the page out of `llms-full.txt`.

#### Scenario: Per-page markdown exists
- **WHEN** a page listed in `llms.txt` links to a `.md` URL that returns 200
- **THEN** that file is cached and returned as the page text

#### Scenario: Only the full text exists
- **WHEN** the per-page URL returns 404 and `llms-full.txt` contains a section with the page title
- **THEN** that section is returned as the page text

### Requirement: The cache can be filled outside a session
The system SHALL provide `snotra refresh`, which refreshes every source of the current project and reports per source its outcome (fetched, unchanged or failed).

#### Scenario: Refresh command
- **WHEN** `snotra refresh` runs in a repository with two sources
- **THEN** both are refreshed and one line per source states fetched, unchanged or failed

