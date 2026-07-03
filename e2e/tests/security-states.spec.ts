import { expect, test } from "@playwright/test";

import { gotoApp } from "../helpers/navigation";

test.describe("Permission enforcement", () => {
  test("admin user sees management nav @flow:Permission Enforcement", async ({ page }) => {
    await gotoApp(page, "/dashboard");
    await expect(page.getByRole("link", { name: "Yönetim" })).toBeVisible();
    await expect(page.getByRole("link", { name: "Toplantılar", exact: true })).toBeVisible();
  });

  test("permission-gated create buttons visible for admin @flow:Permission Enforcement @flow:Success Flows", async ({
    page,
  }) => {
    await gotoApp(page, "/meetings");
    await expect(page.getByRole("link", { name: /Yeni Toplantı/i })).toBeVisible();
    await gotoApp(page, "/decisions");
    await expect(page.getByRole("link", { name: /Yeni Karar/i })).toBeVisible();
  });
});

test.describe("UI states", () => {
  test("invalid entity shows error state @flow:Error States", async ({ page }) => {
    await gotoApp(page, "/meetings/00000000-0000-0000-0000-000000000099");
    await expect(page.locator("text=/bulunamadı|yüklenemedi|hata/i").first()).toBeVisible({
      timeout: 30_000,
    });
  });

  test("theme toggle not implemented — dark class CSS only @flow:Dark/Light Theme", async ({
    page,
  }) => {
    await gotoApp(page, "/dashboard");
    const hasToggle = await page
      .getByRole("button", { name: /tema|theme|karanlık|dark|light/i })
      .isVisible()
      .catch(() => false);

    if (hasToggle) {
      await page.getByRole("button", { name: /tema|theme|karanlık|dark|light/i }).click();
      const htmlClass = await page.locator("html").getAttribute("class");
      expect(htmlClass ?? "").toMatch(/dark|light/i);
    } else {
      const supportsDark = await page.evaluate(() => {
        const styles = [...document.styleSheets];
        return styles.some((sheet) => {
          try {
            return [...sheet.cssRules].some((rule) => rule.cssText.includes(".dark"));
          } catch {
            return false;
          }
        });
      });
      expect(supportsDark).toBeTruthy();
      test.info().annotations.push({
        type: "note",
        description: "UI theme toggle yok; yalnızca CSS dark sınıfı mevcut.",
      });
    }
  });
});
