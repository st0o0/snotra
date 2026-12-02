# negotiated-source Specification

## Purpose
Serve pages on demand through markdown content negotiation, without mirroring the site.
## Requirements
### Requirement: Pages are fetched on demand as markdown
The `negotiated` kind SHALL fetch a page only when it is asked for, with the request header `Accept: text/markdown`, SHALL cache the response with its ETag, and SHALL serve it without its front matter.

#### Scenario: First read
- **WHEN** `read_page` asks for a page that is not cached
- **THEN** one request with `Accept: text/markdown` is sent and the page is cached

#### Scenario: Second read inside the freshness window
- **WHEN** the same page is read again within the freshness window
- **THEN** the cached page is returned and no request is sent

#### Scenario: Server answers with HTML
- **WHEN** the response content type is not markdown
- **THEN** the result says the page is not available as markdown and nothing is cached

#### Scenario: Refresh
- **WHEN** `snotra refresh` runs for a `negotiated` source
- **THEN** no page is fetched and the result is unchanged

### Requirement: Pages are addressed by path or by URL
`read_page` SHALL accept a path relative to the source's base URL or a full URL that lies inside it.

#### Scenario: Full URL inside the source
- **WHEN** `read_page` is called with a URL that starts with the source's base URL
- **THEN** that page is read

#### Scenario: URL outside the source
- **WHEN** the URL does not start with the base URL of any loaded source
- **THEN** the result says so and no request is sent

### Requirement: An optional index lists pages
When the source entry names an `index` URL of a `toc.json`, the kind SHALL list its pages with titles and sections; without it the source has no page list.

#### Scenario: Index configured
- **WHEN** the index has entries with `toc_title` and `href` nested under `children`
- **THEN** `list_pages` shows them with their parent titles as sections

#### Scenario: No index
- **WHEN** no `index` is configured
- **THEN** `list_pages` says the source has no index

