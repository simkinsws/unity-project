# CI Activation Instructions

The repository includes CI workflows under ci-workflows/ for security reasons. A maintainer must move these files into .github/workflows/ to activate CI. The steps:

```bash
mkdir -p .github/workflows
git mv ci-workflows/backend.yml .github/workflows/backend.yml
git mv ci-workflows/docker.yml .github/workflows/docker.yml
git mv ci-workflows/tools.yml .github/workflows/tools.yml
git rm ci-workflows/README.md
git commit -m "ci: activate GitHub Actions workflows"
git push
```

Note: The actor performing these steps must be a repository maintainer or have the `workflow` permission.
