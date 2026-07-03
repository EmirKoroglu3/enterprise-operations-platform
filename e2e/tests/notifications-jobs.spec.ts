import { expect, test } from "@playwright/test";

import { gotoApp } from "../helpers/navigation";

test.describe("Notifications & Jobs", () => {
  test("notifications inbox @flow:Notifications @flow:Success Flows", async ({ page }) => {
    await gotoApp(page, "/notifications");
    await expect(page.getByRole("heading", { name: "Bildirim Merkezi" })).toBeVisible();
  });

  test("notification preferences @flow:Notifications", async ({ page }) => {
    await gotoApp(page, "/notifications/preferences");
    await expect(page.locator("main")).toBeVisible();
  });

  test("background jobs dashboard @flow:Background Jobs @flow:Administration", async ({ page }) => {
    await gotoApp(page, "/jobs");
    await expect(page.getByRole("heading", { name: "Arka Plan İşleri" })).toBeVisible();
  });

  test("failed jobs page @flow:Background Jobs @flow:Error States", async ({ page }) => {
    await gotoApp(page, "/jobs/failed");
    await expect(page.locator("main")).toBeVisible();
  });
});
