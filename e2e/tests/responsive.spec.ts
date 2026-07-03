import { expect, test } from "@playwright/test";

import { gotoApp } from "../helpers/navigation";

const keyPages = [
  { path: "/dashboard", label: "Kurumsal Analitik" },
  { path: "/meetings", label: "Toplantılar" },
  { path: "/search", label: "Kurumsal Arama" },
  { path: "/admin", label: "Yönetim Merkezi" },
];

const viewports = [
  { name: "mobile", width: 390, height: 844 },
  { name: "tablet", width: 834, height: 1194 },
  { name: "desktop", width: 1280, height: 720 },
] as const;

for (const viewport of viewports) {
  for (const entry of keyPages) {
    test(`responsive ${viewport.name}: ${entry.path} @flow:Responsive Viewports`, async ({
      page,
    }) => {
      await page.setViewportSize({ width: viewport.width, height: viewport.height });
      await gotoApp(page, entry.path);
      await expect(page.getByRole("heading", { name: entry.label }).first()).toBeVisible({
        timeout: 30_000,
      });
      await expect(page.getByRole("button", { name: "Çıkış" })).toBeVisible();
    });
  }
}
