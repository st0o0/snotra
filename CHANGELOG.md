# Changelog

## [0.1.0](https://github.com/st0o0/snotra/compare/v0.1.0...v0.1.0) (2026-12-25)


### Features

* add e2e test skill with agent-driven MCP tool validation ([bf848f2](https://github.com/st0o0/snotra/commit/bf848f2e7872f58b725b1b973f6508fe112fc6d7))
* add mcp lookup for documentation sites with llms, docfx, negotiated and html sources ([f5c8f46](https://github.com/st0o0/snotra/commit/f5c8f460ebc21a7756734d0f710d4d5a73cd17a6))
* build search excerpts from the lines that carry the query and measure what search results alone show ([b384e97](https://github.com/st0o0/snotra/commit/b384e97274b6e7d3111fe164cc0c1566b9055eab))
* describe sources and group search hits by page with a ready read call ([9721071](https://github.com/st0o0/snotra/commit/9721071a226b249ed1c44eac30641a2b7a436f4f))
* fold word forms and count heading matches apart from section length in search ([1617f67](https://github.com/st0o0/snotra/commit/1617f671913dcfedcf13887d4ec5a263b32fe8a5))
* match read_page headings by plain text and read several sections in one call ([5ba16ba](https://github.com/st0o0/snotra/commit/5ba16ba5a66694323f93f8cc1f0aeb95eaf3483e))
* mirror the files docfx pages include and show the selected code in the page ([49382a1](https://github.com/st0o0/snotra/commit/49382a188e96420b12b690cbbb70f1653898c46a))
* name missing arguments, annotate tools as read-only and cover the MCP protocol with tests and a native smoke test ([bfe0bde](https://github.com/st0o0/snotra/commit/bfe0bde037c99db9f50910c64f9b119cc5b0c22a))
* order search pages by the summed score of their hits and return six sections by default ([53da3ff](https://github.com/st0o0/snotra/commit/53da3ffb3765f846495ef1d0b56dff8a2a2243f9))
* rank search results by rarity-weighted whole-word matching ([5bd7c72](https://github.com/st0o0/snotra/commit/5bd7c7260afe84f977b9c163b377b43326132e23))
* read a section longer than 6000 characters without its sub-sections and list them with sizes ([79e9015](https://github.com/st0o0/snotra/commit/79e9015efa2087eeea3b13586890b250b46643e2))


### Documentation

* add readme, specs and agent conventions and use the default editorconfig ([1a61c6c](https://github.com/st0o0/snotra/commit/1a61c6cf78b56e03d010eb87a599aa8f0dfd7da8))
* add value benchmark results for 2026-12-13 ([b2e0b0e](https://github.com/st0o0/snotra/commit/b2e0b0ee7a1f3c0d3bd49976b1db2dd5412e437a))
* add value benchmark results for docfx on haiku with 3 runs per cell ([8fe4ee9](https://github.com/st0o0/snotra/commit/8fe4ee9350873418ba5d2759e4955860556bd0dc))
* add value benchmark results for docfx set ([e932dd4](https://github.com/st0o0/snotra/commit/e932dd4aca67331a4997b8d8cfd994cb9011adc0))
* add value benchmark results for docfx set with 3 runs per cell ([84f5d82](https://github.com/st0o0/snotra/commit/84f5d826e716f848faeecd216033213336ca8f41))
* add value benchmark results for llms on haiku with 3 runs per cell ([65167e5](https://github.com/st0o0/snotra/commit/65167e576a61639232c225a24396587f4ea589de))
* add value benchmark results for llms rerun and docfx on sonnet ([7764273](https://github.com/st0o0/snotra/commit/7764273c930f38c3d83127dc304aac0bcfea32d9))
* archive improve-search-ranking change and sync specs ([e9d5d67](https://github.com/st0o0/snotra/commit/e9d5d67bd5082a5b894e9c8c0fcb11d4c19d6d9b))


### Refactoring

* replace literal invisible Unicode chars with \u escapes in HtmlText ([72b3675](https://github.com/st0o0/snotra/commit/72b36753fd65fd78c81246a32bd76ef343634283))

## Changelog
