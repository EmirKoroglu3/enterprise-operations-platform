import { expect, test } from "@playwright/test";

import { uniqueSuffix } from "../helpers/api";
import { gotoApp } from "../helpers/navigation";

test.describe("Meeting lifecycle", () => {
  test("create, publish, agenda, minutes @flow:Meeting Lifecycle @flow:Agenda @flow:Minutes @flow:Success Flows", async ({
    page,
  }) => {
    const title = `E2E Toplantı ${uniqueSuffix()}`;

    await gotoApp(page, "/meetings/new");
    await page.getByLabel("Başlık").fill(title);
    await page.getByRole("button", { name: "Oluştur" }).click();
    await page.waitForURL(/\/meetings\/[0-9a-f-]+$/i, { timeout: 45_000 });

    await expect(page.getByRole("heading", { name: title })).toBeVisible();

    const publishBtn = page.getByRole("button", { name: "Yayınla" });
    if (await publishBtn.isVisible()) {
      await publishBtn.click();
    }

    await page.getByRole("link", { name: "Gündem" }).click();
    await expect(page.getByRole("heading", { name: "Gündem Oluşturucu" })).toBeVisible();
    const agendaTitle = `Gündem maddesi ${uniqueSuffix()}`;
    await page.getByPlaceholder("Başlık").fill(agendaTitle);
    await page.getByRole("button", { name: "Ekle" }).click();
    await expect(page.getByText(agendaTitle)).toBeVisible({ timeout: 20_000 });

    const meetingUrl = page.url().replace(/\/agenda$/, "");
    await gotoApp(page, `${meetingUrl}/minutes`);
    await expect(page.getByRole("heading", { name: "Tutanak Editörü" })).toBeVisible();
  });

  test("meetings list search and empty filter @flow:Meeting Lifecycle @flow:Empty States", async ({
    page,
  }) => {
    await gotoApp(page, "/meetings");
    await expect(page.getByRole("heading", { name: "Toplantılar" })).toBeVisible();

    await page.getByPlaceholder("Toplantı ara...").fill("zzzz-nonexistent-meeting-99999");
    await page.getByRole("button", { name: "Ara" }).click();
    await expect(page.getByText("Toplantı bulunamadı")).toBeVisible({ timeout: 20_000 });
  });

  test("meeting detail tabs @flow:Meeting Lifecycle", async ({ page }) => {
    await gotoApp(page, "/meetings");
    await page.locator("table tbody tr a").first().click({ timeout: 20_000 }).catch(async () => {
      await gotoApp(page, "/meetings/new");
      await page.getByLabel("Başlık").fill(`Tab Test ${uniqueSuffix()}`);
      await page.getByRole("button", { name: "Oluştur" }).click();
      await page.waitForURL(/\/meetings\/[0-9a-f-]+$/i);
    });

    await page.getByRole("tab", { name: "Katılımcılar" }).click();
    await page.getByRole("tab", { name: "Belgeler" }).click();
    await expect(page.getByRole("tab", { name: "Belgeler" })).toHaveAttribute(
      "data-state",
      "active",
    );
  });
});
