import { join } from "path";

import { expect, test } from "@playwright/test";

import { loginViaApi } from "../helpers/api";
import { gotoApp } from "../helpers/navigation";

const outputDir = join(__dirname, "..", "..", "docs", "assets", "screenshots");

async function waitForPageReady(page: import("@playwright/test").Page): Promise<void> {
  await expect(page.locator(".skeleton-shimmer")).toHaveCount(0, { timeout: 45_000 });
  await page.waitForTimeout(500);
}

type Shot = {
  route: string;
  file: string;
  ready?: (page: import("@playwright/test").Page) => Promise<void>;
};

const pages: Shot[] = [
  {
    route: "/dashboard/executive",
    file: "dashboard-executive.png",
    ready: async (page) => {
      await page.getByRole("heading", { name: "Yönetici Paneli", level: 1 }).waitFor();
    },
  },
  {
    route: "/meetings",
    file: "meetings-list.png",
    ready: async (page) => {
      await page.getByRole("heading", { name: "Toplantılar", level: 1 }).waitFor();
    },
  },
  {
    route: "/workflows/library",
    file: "workflow-designer.png",
    ready: async (page) => {
      await page.getByRole("heading", { name: "İş Akışı Kütüphanesi", level: 1 }).waitFor();
    },
  },
  {
    route: "/admin/users",
    file: "admin-users.png",
    ready: async (page) => {
      await page.getByRole("heading", { name: "Kullanıcılar", level: 1 }).waitFor();
    },
  },
];

test.describe("README screenshots", () => {
  test.use({ viewport: { width: 1440, height: 900 } });

  test("capture marketing screenshots", async ({ page }) => {
    test.setTimeout(180_000);
    await loginViaApi(page.request);

    for (const shot of pages) {
      await gotoApp(page, shot.route);
      if (shot.ready) await shot.ready(page);
      await waitForPageReady(page);
      await page.screenshot({
        path: join(outputDir, shot.file),
        fullPage: false,
        animations: "disabled",
      });
    }
  });
});
