import { expect, test } from "@playwright/test";

import { authHeaders, loginViaApi, uniqueSuffix } from "../helpers/api";
import { gotoApp } from "../helpers/navigation";

test.describe("Administration — Users & Roles", () => {
  test("user CRUD lifecycle @flow:User CRUD @flow:Administration @flow:Success Flows", async ({
    page,
    request,
  }) => {
    const suffix = uniqueSuffix();
    const email = `e2e.user.${suffix}@eop.local`;

    await gotoApp(page, "/admin/users");
    await expect(page.getByRole("heading", { name: "Kullanıcılar" })).toBeVisible();

    await page.getByRole("link", { name: /Yeni Kullanıcı/i }).click();
    await page.getByLabel("E-posta").fill(email);
    await page.locator("#firstName").fill("E2E");
    await page.locator("#lastName").fill("User");
    await page.locator("#password").fill("Test1234!");
    await page.getByRole("button", { name: "Oluştur" }).click();
    await page.waitForURL(/\/admin\/users\/[0-9a-f-]+$/i, { timeout: 45_000 });

    await gotoApp(page, "/admin/users");
    await page.getByPlaceholder("E-posta veya ad ara...").fill(email);
    await page.getByRole("button", { name: "Ara" }).click();
    await expect(page.getByText(email)).toBeVisible({ timeout: 20_000 });

    const token = await loginViaApi(request);
    const listRes = await request.get(
      `${process.env.E2E_API_URL ?? "http://localhost:5080"}/api/admin/users?search=${encodeURIComponent(email)}`,
      { headers: authHeaders(token) },
    );
    expect(listRes.ok()).toBeTruthy();
  });

  test("role CRUD and permission assignment @flow:Role CRUD @flow:Permission Assignment @flow:Administration @flow:Success Flows", async ({
    page,
  }) => {
    const suffix = uniqueSuffix();
    const roleName = `E2E Role ${suffix}`;

    await gotoApp(page, "/admin/roles");
    await expect(page.getByRole("heading", { name: "Roller" })).toBeVisible();

    await page.getByRole("link", { name: /Yeni Rol/i }).click();
    await page.getByLabel("Rol Adı").fill(roleName);
    await page.getByLabel("Açıklama").fill("E2E test role");
    await page.getByRole("button", { name: "Oluştur" }).click();
    await page.waitForURL(/\/admin\/roles\/[0-9a-f-]+$/i, { timeout: 45_000 });

    await page.getByPlaceholder("İzin ara...").fill("meetings.read");
    const checkbox = page.getByRole("checkbox").first();
    if (await checkbox.isVisible()) {
      await checkbox.check();
      await page.getByRole("button", { name: "İzinleri Kaydet" }).click();
      await expect(page.locator("text=/kaydedildi|güncellendi|başarı/i").first()).toBeVisible({
        timeout: 15_000,
      });
    }
  });

  test("admin module pages load @flow:Administration", async ({ page }) => {
    const routes: Array<{ path: string; heading: RegExp }> = [
      { path: "/admin", heading: /Yönetim Merkezi/i },
      { path: "/admin/users", heading: /Kullanıcılar/i },
      { path: "/admin/roles", heading: /Roller/i },
      { path: "/admin/permissions", heading: /İzin/i },
      { path: "/admin/tenants", heading: /Kiracı/i },
      { path: "/admin/organization", heading: /Organizasyon/i },
      { path: "/admin/audit", heading: /Denetim/i },
      { path: "/admin/settings", heading: /Ayar/i },
    ];

    for (const route of routes) {
      await gotoApp(page, route.path);
      await expect(page.getByRole("heading", { name: route.heading }).first()).toBeVisible({
        timeout: 30_000,
      });
    }
  });

  test("permissions catalog page @flow:Permission Assignment @flow:Permission Enforcement", async ({
    page,
  }) => {
    await gotoApp(page, "/admin/permissions");
    await expect(page.getByRole("heading", { name: /İzin/i })).toBeVisible();
    await expect(page.locator("table, [role='table'], .border").first()).toBeVisible();
  });
});
