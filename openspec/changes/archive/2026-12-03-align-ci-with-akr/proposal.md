## Why

Three auxiliary workflows (labeler, labels, security) still reference `st0o0/github-workflows` at `v1.0.0` via tag while CI and release already pin `v1.1.0` by SHA. The workflows also differ from AKR in trigger scope, permission placement and a stale `trivy-config` parameter pointing at a `trivy.yaml` that skips a non-existent `docs/` directory. Aligning with AKR keeps both tools identical in CI shape and makes future shared-workflow bumps a single diff.

## What Changes

- Bump `labeler.yml`, `labels.yml`, `security.yml` from `v1.0.0` tag to `v1.1.0` SHA-pinned reference (`f239350bedc5c262e5e0331f07b3fea666ea2866`)
- `labeler.yml`: trigger on all `pull_request` events (drop `types` filter), move permissions to top level, rename job to `labeler`
- `labels.yml`: move `schedule` before `workflow_dispatch`, adjust cron to `0 0 * * 1`, add `pull-requests: write` permission at top level, rename workflow to `Labels`
- `security.yml`: move permissions to top level, remove `trivy-config` input, rename job to `security`
- Delete `trivy.yaml` (skips non-existent `docs/` directory, no longer referenced)

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

(none — this is infrastructure-only, no spec-level behaviour changes)

## Impact

- `.github/workflows/labeler.yml` — rewritten to match AKR
- `.github/workflows/labels.yml` — rewritten to match AKR
- `.github/workflows/security.yml` — rewritten to match AKR
- `trivy.yaml` — deleted
