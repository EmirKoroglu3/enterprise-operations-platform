$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root

if (-not (Test-Path ".env")) {
  Copy-Item ".env.example" ".env"
  Write-Host "Created .env from .env.example"
}

Write-Host "Starting E2E stack..."
docker compose -f docker-compose.e2e.yml up -d postgres redis api web

Write-Host "Running Playwright in Docker..."
docker compose -f docker-compose.e2e.yml --profile e2e run --rm e2e

Write-Host "Reports:"
Write-Host "  HTML: e2e/playwright-report/index.html"
Write-Host "  Flow coverage: e2e/coverage/flow-coverage.html"
