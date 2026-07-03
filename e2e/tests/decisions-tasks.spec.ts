import { expect, test } from "@playwright/test";

import { uniqueSuffix } from "../helpers/api";
import { gotoApp } from "../helpers/navigation";

test.describe("Decisions & Tasks", () => {
  test("decision lifecycle @flow:Decision Lifecycle @flow:Success Flows", async ({ page }) => {
    const title = `E2E Karar ${uniqueSuffix()}`;

    await gotoApp(page, "/decisions/new");
    await page.getByLabel("Başlık").fill(title);
    await page.getByRole("button", { name: "Oluştur" }).click();
    await page.waitForURL(/\/decisions\/[0-9a-f-]+$/i, { timeout: 45_000 });
    await expect(page.getByRole("heading", { name: title })).toBeVisible();
  });

  test("decision validation — create disabled without title @flow:Decision Lifecycle @flow:Validation Errors", async ({
    page,
  }) => {
    await gotoApp(page, "/decisions/new");
    await expect(page.getByRole("button", { name: "Oluştur" })).toBeDisabled();
  });

  test("task lifecycle @flow:Task Lifecycle @flow:Success Flows", async ({ page }) => {
    const title = `E2E Görev ${uniqueSuffix()}`;

    await gotoApp(page, "/tasks/new");
    await page.getByLabel("Başlık").fill(title);
    await page.getByRole("button", { name: "Oluştur" }).click();
    await page.waitForURL(/\/tasks\/[0-9a-f-]+$/i, { timeout: 45_000 });
    await expect(page.getByRole("heading", { name: title })).toBeVisible();
  });

  test("tasks list @flow:Task Lifecycle @flow:Empty States", async ({ page }) => {
    await gotoApp(page, "/tasks");
    await expect(page.getByRole("heading", { name: "Görevler" })).toBeVisible();
    await page.getByPlaceholder("Anahtar kelime…").fill("zzzz-no-task-99999");
    await expect(page.getByRole("heading", { name: "Henüz görev yok" })).toBeVisible({
      timeout: 20_000,
    });
  });
});
