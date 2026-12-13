// Disposable local fixture only. See docs/QA-CYCLE-3.md. No network traffic until input checks pass.
import assert from "node:assert/strict";
import { createRequire } from "node:module";
import { setTimeout as sleep } from "node:timers/promises";

const require = createRequire(new URL("../clients/dashboard/package.json", import.meta.url));
const { request } = require("@playwright/test");
const { STUDIO_QA_ORIGIN, STUDIO_QA_UNIT, STUDIO_QA_PASSWORD } = process.env;
if (!/^https:\/\/localhost:[0-9]{1,5}$/.test(STUDIO_QA_ORIGIN ?? "") ||
    !/^[\da-f]{8}-(?:[\da-f]{4}-){3}[\da-f]{12}$/.test(STUDIO_QA_UNIT ?? "") ||
    !STUDIO_QA_PASSWORD) {
  throw new Error("Specify the disposable localhost HTTPS origin, unit UUID and synthetic reader password.");
}

const contexts = [];
const options = { baseURL: STUDIO_QA_ORIGIN, ignoreHTTPSErrors: true, extraHTTPHeaders: { tenant: "root" } };
async function read(context) {
  const started = performance.now();
  const response = await context.get("/api/v1/workflows/studio?register=true", { maxRedirects: 0 });
  try {
    assert.equal(response.status(), 200);
    const rows = await response.json();
    assert.equal(rows.length, 100);
    for (const row of rows) {
      assert.equal(row.request.unitId, STUDIO_QA_UNIT);
      assert.equal(row.fields.length, 5);
      assert.equal(row.request.requesterId, "00000000-0000-0000-0000-000000000000");
      assert.equal(row.request.status, "Approved");
      assert.equal(row.fields[0].value, "Item " + row.request.subject.split(" ")[1] + "-1");
    }
  } finally {
    await response.dispose();
  }
  return performance.now() - started;
}

async function authenticate() {
  const session = await request.newContext(options);
  try {
    for (let index = 1; index <= 20; index++) {
      if (index > 1) await sleep(8500);
      const response = await session.post("/api/v1/identity/token/issue", {
        data: { email: "studioqa" + index + "@example.invalid", password: STUDIO_QA_PASSWORD },
        maxRedirects: 0,
      });
      assert.equal(response.status(), 200);
      const { accessToken } = await response.json();
      const context = await request.newContext({
        ...options, extraHTTPHeaders: { tenant: "root", Authorization: "Bearer " + accessToken },
      });
      contexts.push(context);
      await read(context);
    }
  } finally {
    await session.dispose();
  }
}

try {
  await authenticate();
  const samples = [];
  const start = performance.now();
  console.log(JSON.stringify({ start: new Date().toISOString() }));
  for (let burst = 1; burst <= 75; burst++) {
    const settled = await Promise.allSettled(contexts.map(read));
    const times = settled.filter(result => result.status === "fulfilled").map(result => result.value);
    samples.push(...times);
    console.log(JSON.stringify({ burst, times }));
    await sleep(Math.max(0, start + burst * 8000 - performance.now()));
  }
  const elapsed = performance.now() - start;
  samples.sort((a, b) => a - b);
  const [p50, p95, p99, max] = [0.5, 0.95, 0.99, 1].map(q => samples[Math.ceil(samples.length * q) - 1]);
  const failed = 1500 - samples.length;
  console.log(JSON.stringify({ elapsed, failed, p50, p95, p99, max }));
  if (failed || p95 >= 500) process.exitCode = 1;
} catch {
  console.error("Local register probe failed during setup or validation. Check the disposable fixture.");
  process.exitCode = 1;
} finally {
  await Promise.all(contexts.map(context => context.dispose()));
}
