import { readFileSync } from "fs";
import { join } from "path";

import type { Page } from "@playwright/test";

import { loginViaApi, type AuthTokenResponse } from "./api";
import { e2eEnv } from "./env";
import { persistAuthStorageState } from "./storage-state";

type StoredSession = AuthTokenResponse & { tenantSlug?: string };

function loadSession(): StoredSession {
  const raw = readFileSync(join("playwright", ".auth", "session.json"), "utf-8");
  return JSON.parse(raw) as StoredSession;
}

async function seedBrowserAuth(
  page: Page,
  auth: StoredSession,
  tenantSlug: string,
): Promise<void> {
  await page.goto("/login", { waitUntil: "domcontentloaded" });
  await page.evaluate(
    ({ session, slug }) => {
      sessionStorage.setItem(
        "eop.session.tokens",
        JSON.stringify({
          accessToken: session.accessToken,
          refreshToken: session.refreshToken,
        }),
      );
      localStorage.setItem(
        "eop-auth",
        JSON.stringify({
          state: {
            accessTokenExpiresAt: session.accessTokenExpiresAt,
            userId: session.userId,
            tenantId: session.tenantId,
            tenantSlug: slug,
            email: session.email,
            roles: session.roles,
            permissions: session.permissions,
            isAuthenticated: true,
          },
          version: 0,
        }),
      );
    },
    { session: auth, slug: tenantSlug },
  );
}

async function waitForAppShell(page: Page): Promise<void> {
  await page.getByRole("button", { name: "Çıkış" }).waitFor({ state: "visible", timeout: 45_000 });
}

/** Navigate and wait until authenticated app shell is ready. */
export async function gotoApp(page: Page, path: string): Promise<void> {
  const auth = loadSession();
  const tenantSlug = auth.tenantSlug ?? e2eEnv.tenantSlug;
  await seedBrowserAuth(page, auth, tenantSlug);
  await page.goto(path, { waitUntil: "domcontentloaded" });
  await waitForAppShell(page);
}

export async function loginViaUi(
  page: Page,
  overrides?: Partial<{
    email: string;
    password: string;
    tenantSlug: string;
  }>,
): Promise<void> {
  const auth = await loginViaApi(page.request, overrides);
  const tenantSlug = overrides?.tenantSlug ?? e2eEnv.tenantSlug;
  persistAuthStorageState(auth);
  await seedBrowserAuth(page, auth, tenantSlug);
  await page.goto("/dashboard", { waitUntil: "domcontentloaded" });
  await waitForAppShell(page);
}

export async function logoutViaUi(page: Page): Promise<void> {
  await page.getByRole("button", { name: "Çıkış" }).click();
  await page.waitForURL("**/login**", { timeout: 30_000 });
}
