import { expect, test, type Locator } from "@playwright/test";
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
  test("Studio approved choice snapshot and signed draft import " + language, async ({ page }) => {
    const ar = language === "ar-OM";
    await page.setViewportSize({ width: 360, height: 812 });
    await seedAuthedSession(page, TEST_USER);
    await installShellMocks(page);
    await mockJsonResponse(page, "**/api/v1/identity/permissions", ["Permissions.Workflows.Request", "Permissions.Workflows.ManageDefinitions"]);
    await mockJsonResponse(page, "**/api/v1/workflows/studio*", []);
    const otherId = "00000000-0000-0000-0000-000000000082";
    await mockJsonResponse(page, "**/api/v1/workflows/definitions", [path, { ...path, id: otherId, unitId: otherId, name: "Other unit" }]);
    await mockJsonResponse(page, "**/api/v1/workflows/studio/sources*", [{ id: "zones", kind: "Postgres" }]);
    await mockJsonResponse(page, "**/api/v1/workflows/studio/lookup", [
      { key: "A", english: "North", arabic: "شمال" }, { key: "B", english: "South", arabic: "جنوب" }
    ]);
    await page.route("**/api/v1/workflows/studio/import", route => route.fulfill({ status: 409, json: { title: "Conflict" } }));
    await page.goto("/studio?culture=" + language);
    await page.locator("select[name=versionId]").selectOption(id);
    const otherPath = page.locator('select[name=versionId] option[value="' + otherId + '"]');
    await expect(otherPath).toHaveCount(1);
    const tools = page.locator(".studio-workspace details");
    await tools.locator("summary").click();
    await tools.getByRole("button", { name: ar ? "عرض المصادر المعتمدة" : "List approved sources" }).click();
    await tools.getByRole("combobox").selectOption("zones");
    const lookup = page.waitForRequest(request => request.url().endsWith("/studio/lookup"));
    await tools.getByRole("button", { name: ar ? "تحميل الخيارات" : "Load choices" }).click();
    expect((await lookup).postDataJSON()).toEqual({ versionId: id, source: "zones" });
    await expect(tools.getByRole("table")).toContainText("شمال");
    await tools.getByRole("button", { name: ar ? "إضافة حقل اختيار" : "Add as choice field" }).click();
    await expect(page.locator("fieldset").last().locator('input[dir="ltr"]').nth(1)).toHaveValue("North");
    await expect(otherPath).toHaveCount(0);
    await tools.locator("input[type=file]").setInputFiles({
      name: "invalid.json", mimeType: "application/json", buffer: Buffer.from(JSON.stringify({ payload: "test", signature: "" }))
    });
    await tools.getByRole("button", { name: ar ? "التحقّق وفتح مسودة" : "Verify and open draft" }).click();
    await expect(tools.getByRole("alert")).toBeVisible();
    await page.locator("fieldset").last().getByRole("button", { name: ar ? "إزالة الحقل" : "Remove field", exact: true }).click();
    await expect(otherPath).toHaveCount(1);
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBeTruthy();
  });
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
        const preview = page.getByRole("region", { name: ar ? /معاينة/ : /Preview/ });
        await expect(preview.getByRole("textbox")).toHaveAccessibleName(ar ? /الحقل 1/ : /Field 1/);
        const table = preview.getByRole("table", { name: ar ? /معاينة/ : /Preview/ });
        await expect(table).toHaveAttribute("lang", ar ? "ar" : "en");
        const editor = page.locator("fieldset").first();
        await editor.locator("input[dir=ltr]").fill("Equipment identification number");
        await editor.locator("input[dir=rtl]").fill("الرقم التعريفي للمعدات في موقع العمل");
        await expect(page.locator("html")).toHaveAttribute("dir", ar ? "rtl" : "ltr");
        expect(await page.locator("html").evaluate(el => el.classList.contains("dark"))).toBe(theme === "dark");
        await page.locator("input[name=subject]").fill("Equipment");
        await page.locator("select[name=versionId]").selectOption(id);
        const sample = preview.getByRole("textbox");
        await sample.fill("00016");
        await sample.press("Enter");
        await expect(preview.getByRole("cell", { name: "00016" })).toBeVisible();
        await sample.fill("00017");
        await page.keyboard.press("Tab");
        const add = preview.getByRole("button", { name: ar ? "إضافة صف تجريبي" : "Add sample row" });
        await expect(add).toBeFocused();
        await page.keyboard.press("Enter");
        await expect(preview.getByRole("cell", { name: "00017" })).toBeVisible();
        await preview.getByRole("button", { name: ar ? "قارئ" : "Reader" }).click();
        await expect(preview.locator("input")).toHaveCount(0);
        await preview.getByRole("button", { name: ar ? "English" : "العربية" }).click();
        await expect(preview.getByRole("columnheader")).toHaveText(ar ? "Equipment identification number" : "الرقم التعريفي للمعدات في موقع العمل");
        await expect(table).toHaveAttribute("lang", ar ? "en" : "ar");
        await expect(preview.getByRole("status")).toContainText(ar ? "قارئ" : "Reader");
        await expect(preview.getByRole("status")).toContainText(ar ? "عدد الصفوف التجريبية · 2" : "Sample rows · 2");
        expect(writes).toEqual([]);
        expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBeTruthy();
        await page.route("**/api/v1/workflows/studio", route => route.fulfill({ status: 409, json: { title: "Conflict" } }));
        const saved = page.waitForRequest(request => request.method() === "POST" && request.url().endsWith("/workflows/studio"));
        await page.getByRole("button", { name: ar ? "حفظ المسودة" : "Save draft" }).press("Enter");
        expect((await saved).postDataJSON()).toMatchObject({
          subject: "Equipment", versionId: id, formId: null,
          fields: [{ english: "Equipment identification number", value: null }],
        });
        expect(writes).toHaveLength(1);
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
    await expect(page.getByRole("main")).toContainText("You do not have access to this page.");
    await expect(page.locator("select")).toHaveCount(0);
  });
}

test("Studio reader preview and scoped register omit protected values and keep codes as text", async ({ page }) => {
  const code = { english: "Asset", arabic: "الأصل", key: "asset", kind: "text", required: true, value: null };
  const note = { ...code, english: "Private", arabic: "داخلي", key: "note", hideFromRegister: true };
  const form = { id, edition: 1, collectionId: id, fields: [code, note], formId: null,
    request: { id, unitId: id, versionId: id, subject: "Equipment", status: "Approved" } };
  const value = "00017 <b>أ</b>";
  await seedAuthedSession(page, TEST_USER);
  await installShellMocks(page);
  await mockJsonResponse(page, "**/api/v1/identity/permissions",
    ["Permissions.Workflows.ManageDefinitions", "Permissions.Workflows.Request", "Permissions.Workflows.ReadStudio"]);
  await mockJsonResponse(page, "**/api/v1/workflows/definitions", [path, { ...path, id: "other", name: "Wrong path" }]);
  await mockJsonResponse(page, "**/api/v1/workflows/studio", []);
  await mockJsonResponse(page, "**/api/v1/workflows/studio?published=true", [form]);
  await page.route("**/api/v1/workflows/studio/register/search", route => {
    const { search } = route.request().postDataJSON();
    const rows = value.includes(search) ? [[{ ...code, value }]] : [];
    return route.fulfill({ json: { rows, total: rows.length, pageSize: 25 } });
  });
  await page.goto("/studio?culture=en-US");
  const select = page.getByRole("combobox", { name: "Approved form" });
  await select.selectOption(id);
  await expect(page.getByRole("table", { name: /Approved register/ })).toBeVisible();
  await expect(page.locator("select[name=versionId] option")).toHaveCount(2);
  await expect(page.getByRole("cell")).toHaveText(value);
  await expect(page.locator("td b")).toHaveCount(0);
  const column = page.getByRole("combobox", { name: "Search in" });
  await expect(column.locator("option")).toHaveCount(2);
  const search = page.getByRole("searchbox", { name: "Search this table" });
  await search.fill("private-sample");
  await expect(page.getByText("Total 0 · Page 1")).toBeVisible();
  await expect(page.getByRole("cell")).toHaveCount(0);
  await search.fill("00017");
  await expect(page.getByRole("cell")).toHaveText(value);
  await page.getByRole("button", { name: "Use as template" }).click();
  const preview = page.locator("form section").last();
  await expect(preview.getByRole("cell")).toHaveCount(0);
  await preview.locator("input").first().fill(value);
  await preview.locator("input").last().fill("private-sample");
  await preview.getByRole("button", { name: "Add sample row" }).click();
  await expect(preview.getByRole("cell")).toHaveCount(2);
  await preview.getByRole("button", { name: "Reader" }).click();
  await expect(preview.getByRole("cell")).toHaveText(value);
  await expect(preview).not.toContainText("private-sample");
});

async function expectReadableAction(button: Locator) {
  await button.focus();
  await button.press("Shift+Tab");
  await button.page().keyboard.press("Tab");
  await expect(button).toBeFocused();
  await expect(button).toHaveCSS("outline-style", "solid");
  const result = await button.evaluate(el => {
    const style = getComputedStyle(el);
    const ctx = document.createElement("canvas").getContext("2d")!;
    function luminance(css: string, brightness = 1) {
      ctx.fillStyle = css;
      ctx.fillRect(0, 0, 1, 1);
      const [r, g, b] = Array.from(ctx.getImageData(0, 0, 1, 1).data, channel => {
        const value = Math.min(1, channel * brightness / 255);
        return value <= 0.04045 ? value / 12.92 : ((value + 0.055) / 1.055) ** 2.4;
      });
      return r * 0.2126 + g * 0.7152 + b * 0.0722;
    }
    const ratio = (a: number, b: number) => (Math.max(a, b) + 0.05) / (Math.min(a, b) + 0.05);
    const ring = luminance(style.outlineColor);
    const base = luminance(getComputedStyle(document.body).backgroundColor);
    return {
      focus: el.matches(":focus-visible"),
      width: parseFloat(style.outlineWidth),
      ring: ratio(ring, base),
      text: [1, 1.05].map(v => ratio(luminance(style.backgroundColor, v), luminance(style.color, v))),
    };
  });
  expect(result.focus).toBe(true);
  expect(result.width).toBeGreaterThanOrEqual(2);
  expect(result.ring).toBeGreaterThanOrEqual(3);
  for (const contrast of result.text) expect(contrast).toBeGreaterThanOrEqual(4.5);
}

for (const language of ["en-US", "ar-OM"]) {
  test("Studio loading, failure and keyboard retry to empty state " + language, async ({ page }) => {
    const ar = language === "ar-OM";
    await page.setViewportSize({ width: 360, height: 812 });
    await page.emulateMedia({ reducedMotion: "reduce" });
    await page.addInitScript(mode => localStorage.setItem("GhaylStudio.theme", mode), ar ? "dark" : "light");
    await seedAuthedSession(page, TEST_USER);
    await installShellMocks(page);
    await mockJsonResponse(page, "**/api/v1/identity/permissions", ["Permissions.Workflows.Request", "Permissions.Workflows.ManageDefinitions"]);
    await mockJsonResponse(page, "**/api/v1/workflows/definitions", [path]);
    let restored = false;
    let release!: () => void;
    const hold = new Promise<void>(resolve => { release = resolve; });
    await page.route("**/api/v1/workflows/studio*", async route => {
      await hold;
      if (restored) await route.fulfill({ json: [] });
      else await route.fulfill({ status: 503, json: { title: "Unavailable" } });
    });
    await page.goto("/studio?culture=" + language);
    try {
      await expect(page.getByText(ar ? "جارٍ التحميل…" : "Loading…", { exact: true }).first()).toBeVisible();
    } finally {
      release();
    }
    const retry = page.getByRole("button", { name: ar ? "إعادة المحاولة" : "Retry", exact: true });
    await expect(retry).toBeVisible({ timeout: 20000 });
    await page.evaluate(() => document.documentElement.style.setProperty("--primary", "oklch(0.75 0.2 232)"));
    await expectReadableAction(retry);
    restored = true;
    await retry.press("Enter");
    await expect(page.getByText(ar ? "لا توجد سجلات للعرض" : "No records to show", { exact: true })).toBeVisible();
    await expectReadableAction(page.getByRole("button", { name: ar ? "حفظ المسودة" : "Save draft", exact: true }));
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  });
}

for (const language of ["ar-OM", "en-US"]) {
  test("Studio register pages, resets search and retries " + language, async ({ page }) => {
    const ar = language === "ar-OM";
    const field = { english: "Asset", arabic: "الأصل", kind: "choice", key: "asset",
      choices: [{ key: "ok", english: "Available", arabic: "متاح" }] };
    const earlier = { ...field, english: "Equipment", arabic: "معدة", value: "ok",
      choices: [{ key: "ok", english: "Ready", arabic: "جاهز" }] };
    const form = { id, edition: 1, collectionId: id, fields: [field], formId: null,
      request: { id, unitId: id, versionId: id, subject: "Inventory", status: "Approved" } };
    await seedAuthedSession(page, TEST_USER);
    await installShellMocks(page);
    await mockJsonResponse(page, "**/api/v1/identity/permissions", ["Permissions.Workflows.ReadStudio"]);
    await mockJsonResponse(page, "**/api/v1/workflows/definitions", []);
    await mockJsonResponse(page, "**/api/v1/workflows/studio", []);
    await mockJsonResponse(page, "**/api/v1/workflows/studio?published=true", [form]);
    const term = ar ? "معدة" : "Equipment";
    let fail = true;
    await page.route("**/api/v1/workflows/studio/register/search", route => {
      const body = route.request().postDataJSON();
      expect(body.unitId).toBe(id);
      expect(body.collectionId).toBe(id);
      if (body.search) expect(body.page).toBe(1);
      if (body.search === term && fail) {
        fail = false;
        return route.fulfill({ status: 403, json: {} });
      }
      const row = body.search ? earlier : { ...field, value: body.page === 2 ? "ok" : "Row-1" };
      return route.fulfill({ json: { rows: [[row]], pageSize: 25, total: body.search ? 1 : 26 } });
    });
    await page.goto("/studio?culture=" + language);
    await page.getByRole("combobox", { name: ar ? "النموذج المعتمد" : "Approved form" }).selectOption(id);
    const next = page.getByRole("button", { name: ar ? "الصفحة التالية" : "Next page" });
    await expect(page.getByRole("cell")).toHaveText("Row-1");
    await next.click();
    await expect(page.getByRole("cell")).toHaveText(ar ? "متاح" : "Available");
    await expect(next).toBeDisabled();
    const column = page.getByRole("combobox", { name: ar ? "نطاق البحث" : "Search in" });
    const scoped = page.waitForRequest(r => r.url().endsWith("/studio/register/search") &&
      r.postDataJSON().fieldKey === "asset");
    await column.selectOption("asset");
    expect((await scoped).postDataJSON()).toMatchObject({ page: 1, search: "", fieldKey: "asset" });
    await expect(page.getByRole("cell")).toHaveText("Row-1");
    await column.selectOption("");
    await expect(page.getByRole("cell")).toHaveText("Row-1");
    await page.getByRole("searchbox").fill(term);
    await expect(page.getByRole("alert").first()).toBeVisible();
    await expect(page.getByRole("cell")).toHaveCount(0);
    await page.getByRole("button", { name: ar ? "إعادة المحاولة" : "Retry" }).click();
    await expect(page.getByRole("cell")).toContainText(term);
    await expect(page.getByRole("cell")).toContainText(ar ? "جاهز" : "Ready");
    await expect(page.getByRole("cell")).not.toContainText(ar ? "متاح" : "Available");
    await expect(next).toBeDisabled();
    await page.getByRole("searchbox").clear();
    await expect(page.getByRole("cell")).toHaveText("Row-1");
    await expect(next).toBeEnabled();
  });
}
