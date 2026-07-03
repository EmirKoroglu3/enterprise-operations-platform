# Contributing to EOP

Thank you for your interest in contributing to the Enterprise Operations Platform. This document explains how to get started and what we expect from pull requests.

## Code of Conduct

Please read and follow our [Code of Conduct](CODE_OF_CONDUCT.md).

## How to Contribute

1. **Fork** the repository and create a feature branch from `main`.
2. **Set up** your local environment (see [README.md](README.md)).
3. **Make changes** with focused commits and clear messages.
4. **Run checks** before opening a PR:
   ```bash
   dotnet build
   dotnet test
   cd eop-web && npm run lint && npm run build
   ```
5. **Open a pull request** using the PR template and link related issues.

## Development Guidelines

- Follow existing patterns: Clean Architecture boundaries, CQRS handlers, FluentValidation, and React/Next.js conventions in `eop-web`.
- Keep changes scoped — one concern per PR when possible.
- Do not commit secrets, `.env` files, or generated `bin/` / `obj/` / `node_modules/` artifacts.
- Add or update tests when behavior changes.
- Update documentation in `docs/` when APIs or modules change.

## Commit Messages

Use clear, imperative subject lines:

```
fix(analytics): serialize dashboard queries on shared DbContext
docs(readme): add Docker quick start section
test(e2e): cover decision search flow
```

## Pull Request Checklist

- [ ] `dotnet build` succeeds with zero warnings/errors
- [ ] `dotnet test` passes
- [ ] `npm run lint` and `npm run build` pass in `eop-web` (if web files changed)
- [ ] No secrets or credentials in the diff
- [ ] CHANGELOG.md updated for user-visible changes (Unreleased section)

## Questions

Open a [Discussion](https://github.com/your-org/eop/discussions) or issue labeled `question` for help.
