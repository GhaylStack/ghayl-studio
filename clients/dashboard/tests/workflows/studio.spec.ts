import { expect, test } from "@playwright/test";
import { mockJsonResponse } from "../helpers/api-mocks";
import { seedAuthedSession, TEST_USER } from "../helpers/auth-seed";
import { installShellMocks } from "../helpers/shell-mocks";

const id = "00000000-0000-0000-0000-000000000081";
const path = { id, familyId: id, name: "Service review", active: true, version: 1, unitId: id,
  preventSelfApproval: true, steps: [{ name: "Supervisor", assigneeKind: "User", targetId: id }] };

for (const [language, title] of [["ar-OM", "استوديو النماذج"], ["en-US", "Form studio"]] as const) {
  test("Studio requester workspace " + language, async ({ page }) => {
    await page.setViewportSize({ width: 375, height: 812 });
    await seedAuthedSession(page, TEST_USER);
    await installShellMocks(page);
    await mockJsonResponse(page, "**/api/v1/identity/permissions", ["Permissions.Workflows.Request", "Permissions.Workflows.ManageDefinitions"]);
    await mockJsonResponse(page, "**/api/v1/workflows/definitions", [path]);
    await mockJsonResponse(page, "**/api/v1/workflows/studio*", []);
    await page.goto("/studio?culture=" + language);
    await expect(page.getByRole("heading", { name: title })).toBeVisible();
    await expect(page.locator("input[name=subject]")).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBeTruthy();
  });
}

for (const language of ["ar-OM", "en-US"]) {
  for (const width of [360, 768, 1440]) {
    for (const theme of ["light", "dark"]) {
      test(`Studio sample stays local ${language} ${width} ${theme}`, async ({ page }) => {
        const ar = language === "ar-OM";
        await page.setViewportSize({ width, height: 900 });
        await page.addInitScript(mode => localStorage.setItem("GhaylStudio.theme", mode), theme);
        await seedAuthedSession(page, TEST_USER);
        await installShellMocks(page);
        await mockJsonResponse(page, "**/api/v1/identity/permissions", ["Permissions.Workflows.Request", "Permissions.Workflows.ManageDefinitions"]);
        await mockJsonResponse(page, "**/api/v1/workflows/definitions", [path]);
        await mockJsonResponse(page, "**/api/v1/workflows/studio*", []);
        const writes: string[] = [];
        page.on("request", request => {
          if (request.method() === "POST" && request.url().includes("/workflows/")) writes.push(request.url());
        });
        await page.goto("/studio?culture=" + language);
        const editor = page.locator("fieldset").first();
        await editor.locator("input[dir=ltr]").fill("Equipment identification number");
        await editor.locator("input[dir=rtl]").fill("الرقم التعريفي للمعدات في موقع العمل");
        await expect(page.locator("html")).toHaveAttribute("dir", ar ? "rtl" : "ltr");
        expect(await page.locator("html").evaluate(el => el.classList.contains("dark"))).toBe(theme === "dark");
        const preview = page.locator("form section").last();
        await preview.locator("input").fill("00017");
        await page.keyboard.press("Tab");
        const add = preview.getByRole("button", { name: ar ? "إضافة صف تجريبي" : "Add sample row" });
        await expect(add).toBeFocused();
        await page.keyboard.press("Enter");
        await expect(preview.getByRole("cell", { name: "00017" })).toBeVisible();
        await preview.getByRole("button", { name: ar ? "قارئ" : "Reader" }).click();
        await expect(preview.locator("input")).toHaveCount(0);
        await preview.getByRole("button", { name: ar ? "English" : "العربية" }).click();
        await expect(preview.getByRole("columnheader")).toHaveText(ar ? "Equipment identification number" : "الرقم التعريفي للمعدات في موقع العمل");
        expect(writes).toEqual([]);
        expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBeTruthy();
      });
    }
  }
}

for (const [reason, status] of [["role removal", 200], ["permission lookup failure", 503]] as const) {
  test(`Studio discards cached reader permission after ${reason}`, async ({ page }) => {
    await seedAuthedSession(page, TEST_USER);
    await installShellMocks(page);
    await page.addInitScript(() => {
      localStorage.setItem("GhaylStudio.dashboard.permissions", JSON.stringify(["Permissions.Workflows.ReadStudio"]));
    });
    await mockJsonResponse(page, "**/api/v1/identity/permissions", [], { status });
    await mockJsonResponse(page, "**/api/v1/workflows/definitions", []);
    await mockJsonResponse(page, "**/api/v1/workflows/studio*", []);
    await page.goto("/studio?culture=en-US");
    await expect(page.getByText("You do not have access to this page.", { exact: true })).toBeVisible();
    await expect(page.locator("select")).toHaveCount(0);
  });
}
