# Contributing to Project Eclipse

Thanks for contributing! This guide describes how we branch, commit, review, and style code.

## Branch Naming

Create a branch off `develop` (or `main` for hotfixes) using one of these prefixes:

| Prefix | Purpose | Example |
| --- | --- | --- |
| `feature/` | New functionality | `feature/alliance-invites` |
| `fix/` | Bug fix | `fix/jwt-expiry-clock-skew` |
| `chore/` | Tooling, deps, refactor, docs | `chore/bump-efcore` |
| `sprint-` | Sprint-level integration branch | `sprint-001-foundation` |

## Commit Message Format

We follow [Conventional Commits](https://www.conventionalcommits.org/):

```
<type>(<optional scope>): <short summary>

<optional body>

<optional footer>
```

Common types: `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `build`, `ci`, `perf`.

Example:

```
feat(auth): add refresh-token rotation

Implements sliding refresh tokens stored in Redis.

Closes #123
```

## Pull Request Process

1. Keep PRs focused and reasonably small.
2. Ensure the backend builds and tests pass: `dotnet build` and `dotnet test` from `backend/`.
3. Ensure web tools build: `npm ci && npm run build` in the relevant `tools/*` folder.
4. Fill out the PR description: what changed, why, and how it was tested.
5. At least one approval is required before merge.
6. Prefer **squash merge** to keep history linear. Delete the branch after merge.

## Code Style

- **Nullable reference types are enabled** across the backend. Do not suppress nullability warnings without justification.
- **Warnings are treated as errors** (`TreatWarningsAsErrors`). A clean build has zero warnings.
- Follow the repository [`.editorconfig`](.editorconfig) (4-space indent for C#, 2-space for config/TS).
- Prefer expressive names, small methods, and dependency injection over static state.
- Add `TODO` comments (with a short explanation) for anything intentionally deferred to a later sprint.

## Testing Requirements

- Every service and shared library has a corresponding test project under `backend/tests/`.
- New behavior must be covered by unit tests (xUnit + Moq + FluentAssertions).
- Do not merge with failing or skipped tests unless explicitly agreed in the PR.
