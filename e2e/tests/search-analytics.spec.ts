import { expect, test } from "@playwright/test";

import { gotoApp } from "../helpers/navigation";

test.describe("Search & Analytics", () => {
  test("global search @flow:Search @flow:Success Flows", async ({ page }) => {
    await gotoApp(page, "/search");
    await expect(page.getByRole("heading", { name: "Kurumsal Arama" })).toBeVisible();
    await page.getByPlaceholder(/ara/i).first().fill("toplantı");
    await page.getByRole("button", { name: "Ara" }).first().click();
    await expect(page.locator("main")).toBeVisible();
  });

  test("advanced search page @flow:Search", async ({ page }) => {
    await gotoApp(page, "/search/advanced");
    await expect(page.getByRole("heading", { name: "Gelişmiş Arama" })).toBeVisible();
  });

  test("analytics dashboard @flow:Analytics Dashboard @flow:Success Flows", async ({ page }) => {
    await gotoApp(page, "/dashboard");
    await expect(page.getByRole("heading", { name: "Kurumsal Analitik" })).toBeVisible();
  });
});
