# Studio QA cycle 2 • 2026-12-13

Draft [PR #2](https://github.com/GhaylStack/ghayl-studio/pull/2) on `codex/studio-release`. Scope reference [PR #1](https://github.com/GhaylStack/ghayl-studio/pull/1) at `6e4eacc1d2bde326bed67fb62b93c46a87082e60`. No release approval.

## Tested revisions

- Live browser baseline and API under load — `40b677a29b5fae0c9132daad682f1f7eb8f6016d`. Reused Release binaries from `0b19aefc26b4684ee0f6a2c6bed083db4caeb520` after verifying that only documentation and ignore rules differed.
- Dashboard correction — `d2cae8a74438f332bb941fa84e313251c712715e`. Final regression assertion and live role retest — `f5c87626660af814b38379dcba06d1f9d5a7b285`. No API changes during load.
- Linux cloud, four CPU quota, 16 GiB limit. PostgreSQL 18.7, Valkey 9.2.1, seeded disposable database, Vite dashboard, Node 26.14.0, Playwright 1.65.2 Chromium. The coordinator owns Windows and independent checks. Previous build, migration and restore evidence remains in [TEST-EVIDENCE.md](TEST-EVIDENCE.md).

## Live browser and HTTP

The tenant dashboard ran against the local API with separate browser contexts for designer, operator, reviewer, reader and tenant administrator. No interception. Local development certificate accepted only by test clients. Synthetic accounts were created via Identity, email confirmation set in the fixture database, then roles and grants assigned via API. Outbound mail was unavailable. The active workflow required a distinct reviewer.

| Scenario | Evidence |
| --- | --- |
| Four approval journeys | In each of en-US and ar-OM, design a bilingual text field, toggle preview language, select the unit path, save and submit. The reviewer approves. An operator selects the new form, enters `00017`, saves and submits. The reviewer approves again. Four saves, four submissions and four approvals returned 200. Reviewer detail reads before submission returned 404 in all four cases. |
| Two reader grant cycles | In both languages the read-only table showed the localized heading and preserved leading zeros. Search excluded and recovered the row. The administrator revoked the direct grant and restored it using the dashboard. Each revocation left only the placeholder on reload. Published forms and register returned empty arrays for the same reader session. Both restorations recovered the table. |
| One stale write journey | Revoke Request via admin API while the operator retains an open form. Save returned 403. Replaying that payload as reader also returned 403. Restore the grant and retry from the retained page. HTTP 200 and `00018` in draft details. |
| One sibling unit check | With only a grant in the second unit, both published forms and register were empty. Restored the original unit grant. |
| Two keyboard and logout journeys | Tab from page start reached English label, Arabic label, subject, path and save at 18/19/27/28/29 in English and 6/7/15/16/17 in Arabic. Each matched :focus-visible. Shift+Tab returned to path. Both reader sign-outs cleared access and refresh tokens and redirected direct Studio navigation to login. Server-side token invalidation was outside this check. |

The English designer used 1440 px light LTR and Arabic 360 px dark RTL. Reviewer used 768 px dark in both languages. Reader used 360 px. Document width matched viewport at the checked Studio and review steps. Actions used keyboard activation, locator focus and Unicode insertion. The grant start used datetime input fill. Only the separate Tab sequence tested unaided focus order.

## Role removal

With both records visible, removing the reader role while retaining unit scope immediately reduced register results from two to zero. Both existing and fresh sessions returned no workflow permissions. Before the fix the reloaded dashboard kept an empty form selector. React StrictMode cancelled the initial lookup and the cached subject guard skipped its replacement. The dashboard now waits for fresh permission resolution and discards cached grants on lookup failure. This does not erase previously rendered data from idle tabs in real time.

On the corrected build the reader saw the access-denied banner after reload, the grant list lacked workflow permissions, the register remained empty, and fresh login after role restoration recovered two records. The original exact-text assertion also rejected the correct prefixed “Failure ·” banner. The regression now checks the denial text within main and the absence of the selector.

## Commands and fixtures

The commands below were run in separate shells. The sibling work directory contained disposable local drivers, environment settings and fixture IDs. These paths describe the run, not files shipped with the product. No session material belongs in Git. The dashboard regression tests are checked in.

```sh
bash ../work/db2 && bash ../work/live
VITE_API_BASE_URL=https://localhost:7239 npm run dev --prefix clients/dashboard
source ../work/qaenv
node ../work/c2.cjs
node ../work/tenant.cjs
node ../work/load.cjs
node ../work/journey.cjs
node ../work/grant.cjs
node ../work/stale.cjs
node ../work/kbd.cjs
node ../work/role.cjs
node ../work/postrole.cjs
node ../work/probe.cjs
cd clients/dashboard
node_modules/.bin/eslint src/auth/auth-context.tsx tests/workflows/studio.spec.ts
node_modules/.bin/tsc -p tsconfig.app.json --noEmit
npm run test:e2e -- --project=chromium --workers=1 tests/workflows/studio.spec.ts tests/auth/peer-cache.spec.ts tests/auth/session-restore.spec.ts
```

Live runs used tenant `studioqa` and Workflows permissions Request + ManageDefinitions, Request, Approve and ReadStudio respectively for designer, operator, reviewer and reader. Assign the matching direct scope on the same unit. Use a one-step path with preventSelfApproval. The drivers resumed saved fixture stages after correcting request versus form IDs, blank-page storage access and banner text. Counts above refer to completed journeys.

## Register load

The proposed target is 20 users for 10 minutes, p95 below 500 ms and zero unexpected errors. The same cloud host ran services and clients, including concurrent dashboard testing. This was a scoped API read test. No browser paint, login or write latency is included.

A separate root fixture held one approved form and 150 approved five-field entries populated by SQL. Authenticate 20 distinct scoped readers with 8.5 seconds between logins. Warm once per user. Start 75 synchronized bursts of 20 GETs to `/api/v1/workflows/studio?register=true` at eight-second intervals, with one Playwright API context per user. Time from dispatch through JSON decoding, validation and response disposal. Require HTTP success, 100 rows, matching unit and five fields on every row. Report nearest-rank percentiles across successful requests.

**Target missed.** 12:07:05.368–12:17:05.374 UTC, 600.006 seconds. All 1,500 measured pages passed the payload checks, 0 unexpected errors, 2.50 requests/s. p50 889.5 ms, p95 2,727.0 ms, p99 3,337.0 ms, max 3,707.3 ms. This burst pattern and shared CPU limit generalization to production. Keep the gate open.

## Dashboard verification

ESLint reported zero errors and one existing react-refresh/only-export-components warning at auth-context.tsx line 64. TypeScript application check passed. The initial combined run on the reused dev server had 18 passes and three failures, including the two obsolete exact-text assertions and the peer cache poll. After stopping Vite, the following isolated clean command passed 3/3 in 14.7 s.

```sh
npm run test:e2e -- --project=chromium --workers=1 tests/auth/peer-cache.spec.ts tests/workflows/studio.spec.ts -g 'cached reader|another tab'
```

Concurrent branch update `c4cd607` added independent validator and Windows checks. Rebased onto it without conflicts. Verified byte-identical dashboard content with `git diff --exit-code f5c8762 HEAD -- clients/dashboard`. The API load measurement predates those validator changes. The final dashboard revision is `fbd6fbd765ddcbe25464a106c447554781cf6f08`.

After moving aside the stale local Vite lock for the exited test process, the full command above passed **21/21 in 1.1 minutes** on the final revision. This covers 16 Studio tests, four session restore tests and one peer cache test. Mocked shell runs logged SignalR transport errors and do not establish real-time delivery.

## Diagnostic and next step

After the browser suite, a single scoped principal read the same 144,552-byte page. Each cell below is client p50 / p95 in milliseconds, 20 requests per cell. The two clients ran alternating sequential reads, then separate bursts. All 80 measured reads validated successfully. The native HTTPS burst reached p95 1,421.2 ms just to response headers, so Playwright JSON processing alone cannot explain the miss.

| Client | Sequential | One concurrent burst |
| --- | ---: | ---: |
| Node HTTPS | 60.3 / 124.6 | 1,358.6 / 1,424.4 |
| Playwright | 72.9 / 106.2 | 725.4 / 736.5 |

Resume with server traces of the register query, permission resolution, database connection waits and CPU under the same burst pattern on a dedicated runner. Repeat the full target on the integrated API. These diagnostics do not isolate the cause. No CI, privacy, billing, merge or deployment changes.

## خلاصة الجولة الثانية

نجحت أربع رحلات حية لحفظ النماذج والسجلات وتقديمها واعتمادها باللغتين. نجح سحب النطاق وإعادته، ورفض الخادم الحفظ من صفحة مفتوحة بعد سحب الصلاحية. عالجنا بقاء واجهة القارئ بعد إزالة الدور عند إعادة التحميل. نجحت اختبارات المتصفح الآلية وعددها ٢١. لا يضمن ذلك حذف البيانات المعروضة فورًا من تبويب خامل.

نجحت ١٥٠٠ قراءة خلال عشر دقائق لعشرين مستخدمًا. بلغ المئين ٩٥ نحو ٢٧٢٧ مللي ثانية وتجاوز هدف ٥٠٠ مللي ثانية. تبقى بوابة الأداء مفتوحة. الخطوة التالية تتبّع زمن الاستعلام والصلاحيات وانتظار اتصالات قاعدة البيانات على بيئة مستقلة ثم إعادة القياس على النسخة المجمّعة. يتولى المنسق التحقق المستقل على Windows وقرار الدمج.
