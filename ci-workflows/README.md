# CI Workflow Definitions

These GitHub Actions workflow files are stored here (rather than in
`.github/workflows/`) because the automated connector that opened the
initial pull request does not have GitHub's `workflows` permission and is
therefore not allowed to create files under `.github/workflows/`.

## Activating CI

To enable these workflows, move them into the standard location:

```bash
mkdir -p .github/workflows
git mv ci-workflows/backend.yml .github/workflows/backend.yml
git mv ci-workflows/docker.yml  .github/workflows/docker.yml
git mv ci-workflows/tools.yml   .github/workflows/tools.yml
git rm ci-workflows/README.md
git commit -m "ci: activate GitHub Actions workflows"
git push
```

A repository maintainer (or a token with the `workflow` scope) must perform
this move, since only a trusted actor may add `.github/workflows/` files.

## Included workflows

- `backend.yml` — restore, build (warnings-as-errors), and test the .NET solution.
- `docker.yml`  — validate `docker compose` config and build service images.
- `tools.yml`   — install and build the React/Vite web tools.
