import { expect, test } from "@playwright/test";

import { gotoApp } from "../helpers/navigation";

test.describe("Workflows", () => {
  test("workflow list and designer access @flow:Workflow Execution @flow:Success Flows", async ({
    page,
  }) => {
    await gotoApp(page, "/workflows");
    await expect(page.getByRole("heading", { name: /İş Akış/i })).toBeVisible();

    const firstRow = page.locator("table tbody tr").first();
    if (await firstRow.isVisible()) {
      await firstRow.click();
      await expect(page).toHaveURL(/\/workflows\/[0-9a-f-]+/i);
    } else {
      await gotoApp(page, "/workflows/library");
      await expect(page.getByRole("heading", { name: "İş Akışı Kütüphanesi" })).toBeVisible();
    }
  });

  test("workflow library empty or listed @flow:Workflow Execution @flow:Empty States", async ({
    page,
  }) => {
    await gotoApp(page, "/workflows/library");
    await expect(page.locator("main")).toBeVisible();
  });
});
