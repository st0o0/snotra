## 1. Update workflows

- [x] 1.1 Replace `.github/workflows/labeler.yml` with AKR version (v1.1.0 SHA, all PR events, top-level permissions, job name `labeler`)
- [x] 1.2 Replace `.github/workflows/labels.yml` with AKR version (v1.1.0 SHA, cron `0 0 * * 1`, top-level permissions with `pull-requests: write`, schedule before workflow_dispatch)
- [x] 1.3 Replace `.github/workflows/security.yml` with AKR version (v1.1.0 SHA, top-level permissions, drop `trivy-config` input, job name `security`)

## 2. Cleanup

- [x] 2.1 Delete `trivy.yaml` (references non-existent `docs/` directory, no longer needed)

## 3. Validate

- [x] 3.1 Verify all four workflow files match AKR exactly (modulo project-specific names)
