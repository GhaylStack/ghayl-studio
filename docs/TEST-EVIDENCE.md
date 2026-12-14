# Ghayl Studio verification record

[Actions](https://github.com/GhaylStack/ghayl-studio/actions) · [English procedure](en/testing.md) · [إجراءات التحقق](ar/testing.md)

This file lists the evidence required for a candidate commit. No CI outcome is asserted here. Check the run for that exact commit and record failed or skipped jobs separately.

لا يثبت وجود أوامر الاختبار نجاحها. طابق معرّف النسخة مع تشغيل GitHub Actions وأرفق النتائج الفعلية وسجّل أي إخفاق أو تخطٍّ.

| Check | Evidence to retain |
| --- | --- |
| Foundation | Pinned commit `8de49efb83121816f5842628946ce6a6096fc94b`, prepared solution and reviewed `ProductStudioRecords` migration |
| Domain | Release build, architecture report and `Workflows.Tests` results |
| Persistence | Docker-backed integration report with `FullyQualifiedName~WorkflowTests.Studio_` and tenant isolation results |
| Browser | Chromium report and screenshots for `tests/workflows/studio.spec.ts`. HTTP is mocked. |
| Deployment | PostgreSQL upgrade, restart, second migration and backup restoration with synthetic records |

## Live acceptance

Design a text field and a date field, get independent approval and verify that an incomplete entry is rejected.

صمّم حقل نص وحقل تاريخ واطلب اعتمادًا مستقلًا وتحقق من رفض الإدخال الناقص.

```sh
dotnet build src/GhaylStudio.slnx -c Release -warnaserror
dotnet test src/Tests/Workflows.Tests/Workflows.Tests.csproj -c Release
dotnet test src/Tests/Architecture.Tests/Architecture.Tests.csproj -c Release
dotnet test src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --filter "FullyQualifiedName~WorkflowTests.Studio_"
npm ci --prefix clients/dashboard
npm run build --prefix clients/dashboard
npm run lint --prefix clients/dashboard
cd clients/dashboard
npx --no-install playwright install chromium
npm run test:e2e -- --project=chromium tests/workflows/studio.spec.ts
```

## 2026-12-13 · Initial checkpoints

- Windows QA reported **10/10** Workflows unit tests passing on `c6f3732`. This is coordinator-supplied evidence. Neither the test command nor Windows Docker or post-migration results were supplied with that report.
- Linux, SDK 11.0.101, Node 26.14.0. `python3 scripts/bootstrap-foundation.py ../foundation` copied 2,995 files. Integration and validation succeeded. A second bootstrap and integration produced no tracked changes. `npm ci --ignore-scripts --no-audit --no-fund && node scripts/build-docs.mjs` rendered 18 articles. A local HTMLParser check resolved 488 relative src/href references in 22 HTML files.
- `npm run test:e2e -- --project=chromium --workers=2 tests/workflows/studio.spec.ts` on the dashboard at `c6f3732` passed 14/14 in 2 minutes. Two 375 px smoke checks and 12 language × theme × width combinations verified preview isolation, code preservation, focus and layout. Shell realtime negotiation logged failures without a live API. No realtime acceptance is claimed.
- `python3 scripts/prepare-migrations.py` generated the initial Studio table, three tenant-composite restrictive FKs and five indexes. EF tool 11.0.0 reported runtime 11.0.1. Running normalization twice preserved the ID and changed only the two declarations in migration source. `python3 .github/scripts/check-product.py` passed.
- لم يبدأ تشغيل Actions السابق بسبب الفوترة بحسب المنسق. تخص نتيجة Windows النسخة المحددة فقط. المتصفح يستخدم بيانات محاكاة، ولا تثبت المعاينة نجاح الخادم.

## Linux verification · through b62b5a3

The source under test includes the declaration fix in `b62b5a3`. The solution build was already running when documentation and the declarations were committed. The migration project was compiled after normalization. These are workspace results, not a hosted immutable-SHA check.

| Command | Observed |
| --- | --- |
| `dotnet restore src/GhaylStudio.slnx` | Successful, SDK 11.0.101 |
| `dotnet list src/GhaylStudio.slnx package --vulnerable --include-transitive --no-restore` | 62 projects reported no vulnerable packages from the configured NuGet source |
| `npm audit` at root and `npm audit --prefix clients/<app>` | 0 vulnerabilities in each of 3 reports |
| `npm ci --prefix clients/<app> --no-audit --no-fund` | 292 dashboard and 295 admin packages installed |
| `npm run build --prefix clients/<app>` | Both production builds completed |
| `npm run lint --prefix clients/<app>` | Dashboard 0 errors, 12 warnings. Admin 0 errors, 8 warnings. Fast Refresh warnings remain outside Studio. |
| `dotnet test src/Tests/Workflows.Tests/Workflows.Tests.csproj -c Release --no-build` | 10 passed, 0 failed, 0 skipped |
| `npm run test:e2e -- --project=chromium --workers=2 tests/workflows/studio.spec.ts` | During solution build, 12 passed and 2 timed out loading the Arabic shell and English page. |
| `npm run test:e2e -- --project=chromium --workers=1 tests/workflows/studio.spec.ts` | 14 passed in 2.5 minutes. Same timeouts, Vite and mocked HTTP. |
| `Configuration=Release LocalResources__Lifetime=Session bash run-local.sh` | Aspire reached dashboard startup. Developer certificate trust partially failed. PostgreSQL and Valkey image builds failed. Stopped after 300 seconds. |
| `docker build -t studio-pg-qa deploy/docker/postgres` | Alpine 3.24 package-index TLS failure inside Docker. Host HTTPS retrieved the index and confirmed the pinned versions. A temporary build with the host CA mounted also failed. No certificate checks disabled. |

اكتمل بناء الواجهتين ونجحت اختبارات الوحدة. اجتاز المتصفح ١٤ حالة عند تنفيذها بالتتابع بعد انتهاء مهلتين في الجولة المتوازية. لم يكتمل تشغيل Aspire من البداية بسبب تعذّر بناء صور الخدمات. لا يشمل فحص تبعيات التطبيق صور الحاويات.

## Local PostgreSQL and browser rehearsal · 2026-12-13

Used the built Release API and migration binaries, an isolated PostgreSQL 18.7 Alpine instance with ICU, Valkey 9.2.1, local file storage and Vite. These results cover the API source at `b62b5a3`. The only implementation change in `0b19aef` indexes the last test decision directly to resolve S6608 and CA1826. The live browser used a local development certificate exception and an API-issued token in the test browser storage. No HTTP mocks were used in this run. This does not exercise the interactive login page.

1. `dotnet run --project src/Host/GhaylStudio.DbMigrator -c Release --no-build --no-launch-profile -- apply --seed` completed twice. The first pass installed the tenant catalog and module schemas, including six Workflows tables. No API startup migrations.
2. Inserted 500 synthetic definitions and decisions for each of two tenant keys in a disposable database using SQL fixtures. `pg_dump -U postgres -Fc studio` and `pg_restore -U postgres --exit-on-error -d restored` restored into a separate empty database on the same host. Ordered per-tenant digests of IDs, field JSON, actor IDs, timestamps and actions matched via `cmp`. No attachment backup or independent-host disaster recovery claim.
3. A single warm `EXPLAIN (ANALYZE, BUFFERS)` on the tenant/unit-filtered request–intake join, descending by request ID with LIMIT 100, reported 0.300 ms execution and 3.615 ms planning. This excludes grant resolution and serialization.
4. `dotnet run --project src/Host/GhaylStudio.Api -c Release --no-build --no-launch-profile` and `VITE_API_BASE_URL=https://localhost:7239 npm run dev --prefix clients/dashboard`. Issued a synthetic root token, created a unit and active approval path, entered bilingual labels in Chromium, saved a draft (HTTP 200), opened its details, then reloaded the Arabic workspace and verified RTL and the persisted subject. Twenty consecutive authorized detail reads returned the Arabic label. During compilation the client observed p50 411 ms and p95 1,526 ms. This small run is insufficient to close the load gate.
5. On the disposable database only, denied new connections and terminated its client sessions. Readiness changed from 200 to 503, liveness stayed 200, readiness returned to 200 after reconnect. The audit fallback directory appeared during the exercise. Restrict access, preserve it outside source control and reconcile failed audit writes privately before declaring recovery.

نجحت تجربة الترحيل مرتين والاستعادة في قاعدة منفصلة على المضيف نفسه. تطابقت بصمات ألف سجل تجريبي وقراراته. حُفظت مسودة عبر المتصفح والخادم الفعلي وتأكد ظهورها بعد إعادة التحميل. استجابت الجاهزية لانقطاع قاعدة الاختبار وتعافت. يبقى التحقق من نسخ المرفقات واستعادة السجلات المتأخرة والاختبار تحت حمل ممثّل مطلوبًا.

## Release checks · 0b19aef

All 105 .NET results below passed with no skips. These are the selected suites, not every test in the solution. Separate test builds used the same application source and final integration test fix. The first full build caught CA1307. The second caught CA1826 and S6608 in the audit assertion. All were fixed without analyzer suppression.

| Test project or filter | Passed | Scope |
| --- | ---: | --- |
| Architecture.Tests | 64 | Includes contracts, localization, isolation and endpoints |
| Workflows.Tests | 10 | 7 Intake cases and 3 workflow cases |
| FullyQualifiedName~WorkflowTests.Studio_ | 4 | In-process HTTP, real PostgreSQL 18.7 and RustFS 1.0.7 fixtures |
| Extended integration selection | 27 | 10 token expiry, 4 refresh revocation, 2 token refresh, 2 session isolation, 3 file isolation, 3 storage and 3 health |

The Studio tests exercise concurrent retries, revision-bound edits, reserved source IDs, tenant denial, independent approval, immutable corrections, competing releases, additive change checks, layout restoration, reader scope, denied writes and paging past 101 newer unauthorized forms. The paging test seeds synthetic database rows directly. The four cases completed in 63 seconds, the extended selection in 80 seconds.

```sh
dotnet build src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --no-restore --no-dependencies -warnaserror
for project in Workflows.Tests Architecture.Tests Integration.Tests; do
  options=()
  if [ "$project" = Integration.Tests ]; then options=(--filter 'FullyQualifiedName~WorkflowTests.Studio_'); fi
  dotnet test "src/Tests/$project/$project.csproj" -c Release --no-build "${options[@]}" --results-directory "$PWD/TestResults" --logger "trx;LogFileName=$project.trx"
done
python3 .github/scripts/check-product.py --results
dotnet test src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --no-build --filter 'FullyQualifiedName~SessionTenantIsolationTests|FullyQualifiedName~RefreshTokenRevocationTests|FullyQualifiedName~TokenRefreshTests|FullyQualifiedName~TokenExpiryTests|FullyQualifiedName~StorageFlowTests|FullyQualifiedName~FileTenantIsolationTests|FullyQualifiedName~HealthProbesTests' --results-directory "$PWD/TestResults" --logger 'trx;LogFileName=Extended.trx'
```

The product checker confirmed 64 architecture, 10 workflow and 4 targeted integration passes in TRX. The runner warned about a fallback temporary directory. Test artifacts stay out of Git.

نجح ١٠٥ اختبارات محددة في .NET من دون تخطٍّ، بينها أربع حالات خاصة بالمنتج عبر HTTP وقاعدة فعلية و٢٧ حالة إضافية للجلسات والتخزين والصحة. لا يشمل ذلك كل اختبارات الحل أو إقرارًا بجاهزية الإطلاق.

### Final build and restart

- `dotnet build src/GhaylStudio.slnx -c Release --no-restore -warnaserror -m:4` at `0b19aefc26b4684ee0f6a2c6bed083db4caeb520` succeeded in 7m 43.86s with 0 warnings and 0 errors.
- `dotnet ef migrations has-pending-model-changes --project src/Host/GhaylStudio.Migrations.PostgreSQL --startup-project src/Host/GhaylStudio.Api --context WorkflowsDbContext --configuration Release --no-build` reported no changes. The EF tool patch-version notice remains.
- With compilation finished, 20 sequential live GETs on the same draft returned the original Arabic label, p50 55 ms and p95 79 ms. Direct POST checks on duplicate keys and a non-null invalid schema date value returned 400, identical retry 200 and stale changed draft 409.
- Restarting the disposable PostgreSQL container changed its randomly allocated loopback port. With the old endpoint, readiness returned 503 and token issuance 500. Re-resolving the endpoint via `docker port` and restarting the API restored readiness and token issuance. All four direct status checks repeated as expected. Another 20 reads returned the persisted label, p50 87 ms and p95 161 ms. Use stable service discovery. There were four local fallback audit lines after both outage exercises. Recovery of these events remains unverified.
- Normalized class `ProductStudioRecords` and unchanged ID `20261213112713_ProductStudioRecords` verified in both partial sources and the EF metadata. The PR base is excluded by the current Product CI trigger. No branch protections or billing settings changed.

نجح بناء الحل كاملًا بلا تحذيرات أو أخطاء، وتطابق نموذج EF مع الترحيل. تعيّن تحديث عنوان الاتصال بعد تغيير المنفذ التجريبي عند إعادة تشغيل PostgreSQL. عادت الجاهزية وظهرت المسودة المحفوظة بعد إعادة تشغيل الخادم. يلزم التحقق من تسوية أربعة أسطر تدقيق محلية قبل اعتماد الاستعادة.


## Windows laptop verification · ce44a1d

Existing Windows 11 Pro, SDK 11.0.101, Docker Linux 29.10.1, PostgreSQL 18.7, RustFS 1.0.7, Node 26.13.1, Playwright 1.65.2. Tested source **ce44a1d**. A repeat launcher preflight passed once the shared Aspire ports were available.

- Source and test selection passed with Python 3.13.16 using the default Windows encoding environment. Release solution build passed with -warnaserror. Workflows.Tests 11/11, Architecture.Tests 64/64, HTTP filter FullyQualifiedName~WorkflowTests.Studio_ 4/4. Separate session, file, health and organization HTTP filter 106/106. Counts are passed/total.
- Both web clients built. npm audit reported zero known vulnerabilities per client. The transitive NuGet scan returned no vulnerable packages across 62 projects.
- Chromium, one worker, tests/workflows/studio.spec.ts with mocked routes, 16 passed. The original long Windows PATH prevented command resolution. Retried with a process-local PATH and an isolated Vite port. Mocked SignalR warnings do not establish a live connection.
- Separate disposable services used random loopback ports. DbMigrator apply passed twice. pg_dump and pg_restore into another database on the same instance produced identical sorted schema/table inventories (60 tables). This checks the inventory only.
- A separate seeded run reached /health/ready HTTP 200. Chromium signed in with two independent Acme tenant administrator sessions at 360 px Arabic RTL and 1440 px English LTR, read the authenticated profile and opened /studio without horizontal overflow. On a separate empty PostgreSQL fixture, EF generated the reverse SQL and psql executed it with ON_ERROR_STOP. DbMigrator then restored the original schema, table, column name, type and nullability inventory. Result: reversed 20261213112713_ProductStudioRecords to 20261202110440_InitialWorkflows reapplied 653 columns. No operational data was downgraded. The cycle-two register p95 of 2,727 ms missed the 500 ms target. This run does not close the performance gate.

Reproduce from the solution root using the project and filters in product.json. Use dotnet build src/GhaylStudio.slnx -c Release -warnaserror -m:2, dotnet test for each project with -c Release --no-build and the indicated filters, npm run build per client and the Chromium product spec with --workers=1. The live probe ran the Release API and Vite directly with test-only PostgreSQL, Valkey, RustFS and Mailpit. No stock Aspire startup, clean OS install, production data rollback, off-host object recovery or final CI pass is inferred.

## Cycle 3 · Windows register and release checks

[Detailed evidence and commands](QA-CYCLE-3.md) · [scope ledger](ACCEPTANCE.md) · [rounded burst times](qa-register-times.csv)

At 5d7296c the Windows register probe validated 1,500 pages over 600.009 seconds using 20 scoped readers. The p95 was 140.06 ms with zero errors. The original Linux result was not reproduced on the Windows host. Twelve live browser journeys, restart/correction and two independent templates passed. The 1e0d858 HTTP selection passed 8/8 and aff38ef dashboard regression passed 19/19. Unit 11/11, architecture 64/64. No public release decision follows from this result.

## Permission isolation and populated rollback · 13 December 2026

At 38edcec on Windows 11, Release compiled with -warnaserror -m:2, zero warnings or errors. Verified the API assembly revision. Ran dotnet test -c Release --no-build for Workflows.Tests (11/11), Architecture.Tests (64/64) and Integration.Tests (21/21). The latter filter was FullyQualifiedName~WorkflowTests.Studio_|FullyQualifiedName~TenantHeaderOverrideTests|FullyQualifiedName~PermissionCacheInvalidationTests. The TRX contained 8 product tests, 8 header tests and 5 invalidation tests. All passed. The permission key now identifies the user's home tenant as well as the user. The shared loader creates and disposes its own tenant scope. Warm cross-tenant lookup, cold root override and role invalidation were exercised against PostgreSQL.

The separate recovery rehearsal used aff38ef Release binaries. Signed in to the dashboard, uploaded and finalized a private test file, checked the owner's downloaded SHA-256 and denied both metadata and download to a second tenant. Wrote and retried an intake and read it after reload. Stopped the writer and took a PostgreSQL 18.7 custom-format dump plus the corresponding RustFS object. A restore into an isolated populated rehearsal database matched the source. Executing the generated reverse SQL for ProductStudioRecords on that copy removed workflows.Intakes and changed the migration ledger. **Restoring only the schema would lose the intake.**

Restored the pre-downgrade snapshot again to an empty database and a fresh bucket. Compared deterministic sorted JSONB row SHA-256 values across all 72 application and infrastructure tables (966 rows, 215 audit records), and compared the one object's SHA-256. The manifest digest was c6d1ec8f27467017c3bf085b5e6071ba9f376823e34853fde022673e5394e8a9. Reapplied migrations, restarted with fresh Valkey, repeated the authenticated read, content digest and foreign tenant denials. Stopping only the restored database returned readiness 503 and liveness 200. The source remained unchanged. The target containers were on this same Windows machine. Independent disaster recovery still needs another host.

Keep writes and scheduled jobs paused during rollback. Preserve the failed state and reconcile post-snapshot writes. Restore the matching application, catalog, tenant databases and private object versions into a fresh environment and verify hashes, permissions and audit history before resuming. Do not execute the destructive downgrade against a live database.

## Theme lifetime review · c2f8407

Rapid navigation in the related Flow application exposed two tenant-theme HTTP 500 responses while a pooled connection was still opening. Inspection found that the shared theme loader held a request-scoped context. A cache fill can continue after the initiating request disconnects. Tenant and default theme lookups now resolve an independent context per fill. Tenant-store queries without cancellation support finish before their scope is disposed. Cancellation is observed on both sides of that await.

At c2f8407f4ccbdf92a1d575b84cd961c8f2d16b4e, dotnet build -c Release --no-restore -warnaserror -m:2 produced zero warnings and errors. The API binary contained the tested revision. Release test counts were Workflows.Tests 11 · Architecture.Tests 64 · Integration.Tests 36. Parsed the TRX files and required all selected tests to pass. HTTP and integration selection by class was PermissionCacheInvalidationTests 5, TenantThemeTests 12, TenantHeaderOverrideTests 8, WorkflowTests 8, TenantThemeCacheTests 1, SessionTenantIsolationTests 2. SharedThemeFillCompletesAfterRequestScopeDisposal delays both factories until the request has been disposed, then checks that both complete. Existing invalidation and tenant-header checks ran in the same selection.

Reproduction filter for Integration.Tests with dotnet test -c Release --no-build

    --filter "FullyQualifiedName~WorkflowTests.Studio_|FullyQualifiedName~TenantThemeCacheTests|FullyQualifiedName~TenantThemeTests|FullyQualifiedName~TenantHeaderOverrideTests|FullyQualifiedName~PermissionCacheInvalidationTests|FullyQualifiedName~SessionTenantIsolationTests"

These results supersede prior checks for this cache path only. They do not replace clean-system installation, independent-host recovery, assistive technology or required hosted checks.

Before this theme-only follow-up, the ten-service Linux Compose exercise on ea7339b passed configuration validation, migration and the loopback /health/ready probe. Both admin and dashboard /config.json reported the expected API base. Used unique project verify-studio-66200a8c on Docker Desktop. This was not a clean native install.

## Studio keyboard and contrast review

13 December 2026 · UI source 01a5f017032da40c79fe892837399d52458453ec · previous 9d58337. Windows desktop, Chromium 159.0.8154.6, Playwright 1.65.2, axe-core 4.14.1. The local API carried c2f8407 and served a disposable Acme fixture. The two frontend changes did not touch the API.

The initial [cycle-three sample](QA-CYCLE-3.md) did not focus the primary actions before evaluating them. The expanded test found insufficient contrast on blue actions. Default buttons now cap brand lightness and chroma, set opaque white labels and use a separate solid foreground outline. The admin signal alias follows the same rule. Studio also separates the error alert and Retry, and adds outlines to form controls. At 1440 × 900 the focused save action initially ended exactly at y=900. With the scroll margin it ends at y=884. The desktop rerun verified the complete outline in both languages and themes.

A temporary driver used a signed-in designer, the dashboard on port 17532 and real HTTPS API on 17531. It held the register request open, simulated a 503 with the title “Unavailable” and then allowed live recovery. Keyboard navigation from the page reached Retry in five Tab presses at 360 px and seventeen at 768 and 1440 px. Enter restored the workspace. Tab navigation covered bilingual labels, mixed-script preview, subject, approval path and Save draft. Shift+Tab returned to the path. Each of 12 combinations (three widths, ar-OM and en-US, light and dark) had visible focus on Retry, the first label input and Save with zero page overflow. The driver used reduced motion and stopped before saving. See the earlier live matrix for submissions and approvals.

Screenshot review covered 48 after images and six comparison sheets. Menus mirrored correctly, field labels remained readable and primary actions were distinguishable. The 768 px text inputs scroll internally for long values. Sampled Retry text contrast rose from 3.242–4.312 to 5.997–6.174. Outline versus surrounding surface rose from 1.712–2.747 to 16.724–19.643. Text color was converted to sRGB with Canvas. The other colors came from screenshot pixels. The accompanying local review folder is `review-packages/studio-accessibility` in the coordinator workspace. No session material is required to inspect it.

Axe reported zero color-contrast violations on the post-fix main regions. One field label near the sticky header in each 360 px English theme was indeterminate at the final scroll position. It was legible when in view in the earlier input captures. Some loading screens had no axe-evaluable nodes and were visually checked. These findings support the scoped local journey. They do not substitute for a human screen-reader session or general WCAG certification.

Both clients passed TypeScript and Vite production builds and full ESLint with zero errors (admin 8 warnings, dashboard 12 warnings). The single-worker Chromium selection passed 25/25, including 19 Studio and six authentication checks. The checked-in Studio test forces a bright accent and verifies keyboard focus, outline and text ratios including the hover brightness allowance. The initial dashboard build ran before the desktop scroll-margin adjustment. Vite built again after it. The isolated Playwright config selected port 17532 and temporary output directories. Mock shell realtime warnings did not affect the assertions.

```powershell
# Run in each client
node node_modules/typescript/bin/tsc -b
node node_modules/vite/bin/vite.js build
node node_modules/eslint/bin/eslint.js .
# Dashboard only
node node_modules/@playwright/test/cli.js test tests/workflows/studio.spec.ts tests/auth/auth-typography.spec.ts --workers=1 --project=chromium
```

## Studio preview keyboard isolation

2026-12-14 (Muscat) · Windows · source 6f5f06c79c772e1e1e998a6fd530d1e343a68c53 · ST-11

On the previous implementation, the new English 360 px light-mode case entered a sample with a valid subject, path and labels. Enter triggered draft navigation and the expected sample cell never appeared. Separate native forms now keep preview input and draft submission independent.

- Chromium, one worker, route mocks, Vite on localhost 19212. All 19 tests in `clients/dashboard/tests/workflows/studio.spec.ts` passed in 37.1 s. The 12 combinations of Arabic/English, 360/768/1440 px and both themes checked Enter inside the text field, Tab and Enter on Add, named table and text field, language and status updates, and no workflow POST before explicit Save. Save sent one draft POST with the chosen version, subject and null field value. The mock returned 409 to avoid a real write. No server persistence was claimed. Background SignalR negotiation warnings occurred without a live backend.
- The first suite run also caught a transient focus contrast ratio of 1.04 on Save. The keyboard outline now appears without a transition. The same 3:1 minimum focus and 4.5:1 text checks passed on retry and save in the final suite.
- From clients/dashboard, `tsc -b`, `vite build` and `eslint src/pages/studio tests/workflows/studio.spec.ts` passed. From the repository root, `node scripts/build-docs.mjs` with marked 17.0.5 rebuilt 18 articles and bilingual search. A second build produced no tracked handbook changes.
- Manual speech output is still unverified. Use the [English](en/testing.md) or [Arabic](ar/testing.md) procedure with a screen reader. This UI check did not rerun API, load, recovery or clean-host acceptance.

## Verified transfer and approved choices

2026-12-14 · Windows · candidate 36df9b5dbc5c5b9412bf6e8d7827fa5d59ce03bf

The first architecture run flagged a direct HTTP context dependency in the exchange service. Cache control now lives at the endpoint. The service returns typed models. The route mapper returns the configured route group.

- Release builds used cached, unchanged dependencies, two logical CPUs and serial MSBuild with warnings as errors. Rebuilt Workflows.Contracts, Workflows, both hosts and the three test projects. API and DbMigrator staged DLLs matched local build hashes. Both hosts, both their Workflows modules and contracts and all three test copies of Workflows reported the candidate revision.
- `dotnet test src/Tests/Workflows.Tests -c Release --no-build` passed 14/14. Cases include signed payload tampering, wrong keys, tenant, environment, unit and format mismatch, entry data and reference rejection, public address pin policy, option bounds and offline HTTPS response decoding.
- `dotnet test src/Tests/Architecture.Tests -c Release --no-build` passed 64/64.
- Dashboard code at eb7ea96 is unchanged in 36df9b5. TypeScript project build, Vite production build and ESLint for `src/pages/studio` and `tests/workflows/studio.spec.ts` passed. One Chromium worker with route mocks on port 19373 passed 21/21, including both languages at 360 px for an approved lookup, inserting choices, limiting paths to the source unit until removal and displaying an invalid import error. Mocked SignalR negotiation warnings were expected. The browser did not perform a live transfer.
- `node scripts/build-docs.mjs` with marked 17.0.5 generated 18 bilingual articles. Rebuilding produced no tracked changes. Both root pages, product articles and search files included the exchange instructions.
- `dotnet test src/Tests/Integration.Tests -c Release --no-build --filter "FullyQualifiedName~WorkflowTests.Studio_"` passed 9/9 with Docker Testcontainers. The [promotion fixture](../src/Tests/Integration.Tests/Tests/Workflows/StudioPromotionTests.cs) rejected draft exports and invalid signatures, checked trusted tenant configuration, imported an approved signed schema twice to one draft, matched its source ID in the journal and independently approved it. A builder with both global permissions and grants in one unit exported there and received 403 on export, import, source listing and lookup in the other. The disposable PostgreSQL catalog returned only the two matching options and excluded an unrelated tenant and unit. The server rejected unapproved aliases, injected query properties and a loopback HTTPS pin.

The transfer test uses two configured environment aliases in one isolated application with ephemeral keys. Separate deployed hosts, operator key custody, dedicated SQL account privileges and a live HTTPS handshake remain deployment checks. No external HTTP request, real credentials, production data or release publication were used.
