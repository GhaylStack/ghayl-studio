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
