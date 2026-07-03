import { expect, test } from "@playwright/test";
import { mkdtempSync, writeFileSync } from "fs";
import { join } from "path";
import { tmpdir } from "os";

import { uniqueSuffix } from "../helpers/api";
import { gotoApp } from "../helpers/navigation";

test.describe("Documents", () => {
  test("upload and list document @flow:Document Upload / Download @flow:File Upload @flow:Success Flows", async ({
    page,
  }) => {
    const fileName = `e2e-doc-${uniqueSuffix()}.txt`;
    const uploadDir = mkdtempSync(join(tmpdir(), "eop-e2e-"));
    const filePath = join(uploadDir, fileName);
    writeFileSync(filePath, `E2E document content ${uniqueSuffix()}`);

    await gotoApp(page, "/documents/upload");
    await expect(page.getByRole("heading", { name: "Yükleme Merkezi" })).toBeVisible();
    await page.locator('input[type="file"]').setInputFiles(filePath);
    await page.getByLabel("Anahtar Kelimeler").fill("e2e,test");
    await page.getByRole("button", { name: "Yükle" }).click();
    await expect(page.getByRole("button", { name: /Yükleniyor/i })).toBeHidden({
      timeout: 30_000,
    });

    await gotoApp(page, "/documents");
    await expect(page.getByRole("heading", { name: "Belgeler" })).toBeVisible();
  });

  test("documents center navigation @flow:Document Upload / Download", async ({ page }) => {
    await gotoApp(page, "/documents");
    await page.getByRole("link", { name: /Yükleme|Yükle/i }).first().click();
    await expect(page).toHaveURL(/\/documents\/upload/);
  });
});
