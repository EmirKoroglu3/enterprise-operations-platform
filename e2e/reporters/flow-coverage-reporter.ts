import { mkdirSync, writeFileSync } from "fs";
import { join } from "path";

import type {
  FullResult,
  Reporter,
  TestCase,
  TestResult,
} from "@playwright/test";

import { E2E_FLOWS } from "../helpers/flows";

type FlowCoverage = {
  generatedAt: string;
  totalFlows: number;
  coveredFlows: number;
  coveragePercent: number;
  flows: Array<{
    name: string;
    covered: boolean;
    tests: string[];
  }>;
  summary: {
    total: number;
    passed: number;
    failed: number;
    skipped: number;
    flaky: number;
  };
};

function extractFlows(test: TestCase): string[] {
  const flows: string[] = [];
  for (const title of test.titlePath()) {
    for (const match of title.matchAll(/@flow:([^@]+)/g)) {
      flows.push(match[1].trim());
    }
  }
  return flows;
}

class FlowCoverageReporter implements Reporter {
  private flowTests = new Map<string, Set<string>>();
  private summary = { total: 0, passed: 0, failed: 0, skipped: 0, flaky: 0 };

  onTestEnd(test: TestCase, result: TestResult): void {
    this.summary.total += 1;
    if (result.status === "passed") this.summary.passed += 1;
    if (result.status === "failed") this.summary.failed += 1;
    if (result.status === "skipped") this.summary.skipped += 1;
    if (result.status === "flaky") this.summary.flaky += 1;

    if (result.status !== "passed" && result.status !== "flaky") return;

    const flows = extractFlows(test);
    for (const flow of flows) {
      const set = this.flowTests.get(flow) ?? new Set<string>();
      set.add(test.title);
      this.flowTests.set(flow, set);
    }
  }

  onEnd(result: FullResult): void {
    const outputDir = join(process.cwd(), "coverage");
    mkdirSync(outputDir, { recursive: true });

    const flows = E2E_FLOWS.map((name) => ({
      name,
      covered: this.flowTests.has(name),
      tests: [...(this.flowTests.get(name) ?? [])],
    }));

    const coveredFlows = flows.filter((f) => f.covered).length;
    const report: FlowCoverage = {
      generatedAt: new Date().toISOString(),
      totalFlows: E2E_FLOWS.length,
      coveredFlows,
      coveragePercent: Math.round((coveredFlows / E2E_FLOWS.length) * 1000) / 10,
      flows,
      summary: { ...this.summary },
    };

    writeFileSync(join(outputDir, "flow-coverage.json"), JSON.stringify(report, null, 2));
    writeFileSync(join(outputDir, "flow-coverage.html"), renderHtml(report, result.status));

    // eslint-disable-next-line no-console
    console.log(
      `\n[e2e] Flow coverage: ${coveredFlows}/${E2E_FLOWS.length} (${report.coveragePercent}%)`,
    );
  }

  printsToStdio(): boolean {
    return true;
  }
}

function renderHtml(report: FlowCoverage, runStatus: string): string {
  const rows = report.flows
    .map(
      (f) => `
      <tr>
        <td>${escapeHtml(f.name)}</td>
        <td class="${f.covered ? "ok" : "miss"}">${f.covered ? "✓" : "✗"}</td>
        <td><ul>${f.tests.map((t) => `<li>${escapeHtml(t)}</li>`).join("") || "<li>—</li>"}</ul></td>
      </tr>`,
    )
    .join("");

  return `<!DOCTYPE html>
<html lang="tr">
<head>
  <meta charset="utf-8" />
  <title>EOP E2E Flow Coverage</title>
  <style>
    body { font-family: system-ui, sans-serif; margin: 2rem; color: #111; }
    h1 { margin-bottom: 0.25rem; }
    .meta { color: #555; margin-bottom: 1.5rem; }
    .stats { display: flex; gap: 1rem; flex-wrap: wrap; margin-bottom: 1.5rem; }
    .card { border: 1px solid #ddd; border-radius: 8px; padding: 1rem 1.25rem; min-width: 140px; }
    table { width: 100%; border-collapse: collapse; }
    th, td { border: 1px solid #ddd; padding: 0.6rem 0.75rem; text-align: left; vertical-align: top; }
    th { background: #f5f5f5; }
    .ok { color: #0a7a2f; font-weight: 700; }
    .miss { color: #b42318; font-weight: 700; }
    ul { margin: 0; padding-left: 1.1rem; }
  </style>
</head>
<body>
  <h1>EOP E2E Flow Coverage</h1>
  <p class="meta">Generated ${escapeHtml(report.generatedAt)} · Run status: ${escapeHtml(runStatus)}</p>
  <div class="stats">
    <div class="card"><strong>Flow Coverage</strong><div>${report.coveredFlows}/${report.totalFlows} (${report.coveragePercent}%)</div></div>
    <div class="card"><strong>Tests Passed</strong><div>${report.summary.passed}</div></div>
    <div class="card"><strong>Tests Failed</strong><div>${report.summary.failed}</div></div>
    <div class="card"><strong>Tests Skipped</strong><div>${report.summary.skipped}</div></div>
  </div>
  <table>
    <thead><tr><th>Flow</th><th>Covered</th><th>Tests</th></tr></thead>
    <tbody>${rows}</tbody>
  </table>
</body>
</html>`;
}

function escapeHtml(value: string): string {
  return value
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}

export default FlowCoverageReporter;
