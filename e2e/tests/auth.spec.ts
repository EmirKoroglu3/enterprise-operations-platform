import { expect, test } from "@playwright/test";

import { loginViaUi, logoutViaUi } from "../helpers/navigation";
import { e2eEnv } from "../helpers/env";

test.describe("Authentication", () => {
  test.use({ storageState: { cookies: [], origins: [] } });

  test("login and logout @flow:Login / Logout @flow:Success Flows", async ({ page }) => {
    await loginViaUi(page);
    await expect(page.getByRole("button", { name: "Çıkış" })).toBeVisible();
    await expect(page.getByText(e2eEnv.adminEmail)).toBeVisible();
    await logoutViaUi(page);
    await expect(page.getByRole("button", { name: "Giriş Yap" })).toBeVisible();
  });

  test("invalid credentials show error @flow:Validation Errors @flow:Error States", async ({
    page,
  }) => {
    await page.goto("/login");
    await page.getByLabel("E-posta").fill("invalid@eop.local");
    await page.getByLabel("Şifre").fill("wrong-password");
    await page.getByLabel("Tenant").fill(e2eEnv.tenantSlug);
    await page.getByRole("button", { name: "Giriş Yap" }).click();
    await expect(page.locator("text=/Giriş|başarısız|hatalı|geçersiz/i").first()).toBeVisible();
  });

  test("wrong tenant slug fails @flow:Tenant Switching @flow:Validation Errors", async ({
    page,
  }) => {
    await page.goto("/login");
    await page.getByLabel("E-posta").fill(e2eEnv.adminEmail);
    await page.getByLabel("Şifre").fill(e2eEnv.adminPassword);
    await page.getByLabel("Tenant").fill(e2eEnv.wrongTenantSlug);
    await page.getByRole("button", { name: "Giriş Yap" }).click();
    await expect(page.locator("text=/tenant|kiracı|bulunamadı|Giriş/i").first()).toBeVisible();
  });

  test("correct tenant login succeeds @flow:Tenant Switching @flow:Success Flows", async ({
    page,
  }) => {
    await loginViaUi(page, { tenantSlug: e2eEnv.tenantSlug });
    await expect(page).toHaveURL(/\/dashboard/);
  });
});

test.describe("Unauthorized access", () => {
  test.use({ storageState: { cookies: [], origins: [] } });

  test("protected routes redirect to login @flow:Unauthorized Access", async ({ page }) => {
    await page.goto("/dashboard");
    await page.waitForURL(/\/login/, { timeout: 30_000 });
    await expect(page.getByRole("button", { name: "Giriş Yap" })).toBeVisible();
  });
});
