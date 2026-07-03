# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Initial open-source release of the Enterprise Operations Platform (EOP).
- ASP.NET Core 9 API with Clean Architecture, CQRS (MediatR), multi-tenant identity, and modular domain services.
- Next.js web application with role-based UI, analytics dashboards, and workflow designer.
- Playwright end-to-end test suite with Docker-based CI workflow.
- Docker Compose stacks for local development and E2E testing.
- Comprehensive internal documentation under `docs/`.

### Security

- Secrets removed from `launchSettings.json`; use `.env` or environment variables for local configuration.
- `.env.example` templates for API and web projects.

## [0.1.0] - 2026-07-03

First public release candidate.

[Unreleased]: https://github.com/your-org/eop/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/your-org/eop/releases/tag/v0.1.0
