import { defineConfig, devices } from "@playwright/test";
import { join } from "path";

const baseURL = process.env.E2E_BASE_URL ?? "http://localhost:3000";
const isCI = !!process.env.CI;
const skipWebServer = process.env.E2E_SKIP_WEB_SERVER === "true";

export default defineConfig({
  testDir: "./tests",
  fullyParallel: false,
  forbidOnly: isCI,
  retries: isCI ? 2 : 0,
  workers: isCI ? 1 : 1,
  timeout: 90_000,
  expect: { timeout: 15_000 },
  globalSetup: require.resolve("./global-setup"),
  globalTeardown: require.resolve("./global-teardown"),
  ...(skipWebServer
    ? {}
    : {
        webServer: {
          command: "npx next dev -p 3000",
          cwd: join(__dirname, "..", "eop-web"),
          url: `${baseURL}/login`,
          reuseExistingServer: !isCI,
          timeout: 240_000,
          env: {
            NEXT_PUBLIC_API_URL: process.env.E2E_API_URL ?? "http://localhost:5080",
          },
        },
      }),
  reporter: [
    ["list"],
    ["html", { open: "never", outputFolder: "playwright-report" }],
    ["junit", { outputFile: "test-results/junit.xml" }],
    ["json", { outputFile: "test-results/results.json" }],
    [require.resolve("./reporters/flow-coverage-reporter")],
  ],
  use: {
    baseURL,
    trace: "retain-on-failure",
    screenshot: "only-on-failure",
    video: "retain-on-failure",
    actionTimeout: 20_000,
    navigationTimeout: 45_000,
  },
  projects: [
    {
      name: "setup",
      testMatch: /.*\.setup\.ts/,
    },
    {
      name: "chromium",
      dependencies: ["setup"],
      testIgnore: /api-.*\.spec\.ts/,
      use: {
        ...devices["Desktop Chrome"],
      },
    },
    {
      name: "api",
      dependencies: ["setup"],
      testMatch: /api-.*\.spec\.ts/,
    },
  ],
  outputDir: "test-results",
});
