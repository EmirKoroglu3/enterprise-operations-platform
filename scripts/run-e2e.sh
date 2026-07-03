#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

if [[ ! -f .env ]]; then
  cp .env.example .env
  echo "Created .env from .env.example — update secrets if needed."
fi

echo "Starting E2E stack..."
docker compose -f docker-compose.e2e.yml up -d postgres redis api web

echo "Running Playwright in Docker..."
docker compose -f docker-compose.e2e.yml --profile e2e run --rm e2e

echo "Reports:"
echo "  HTML: e2e/playwright-report/index.html"
echo "  Flow coverage: e2e/coverage/flow-coverage.html"
