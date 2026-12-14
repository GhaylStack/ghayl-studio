# Ghayl Studio · 2026-12-13

[Draft PR 2](https://github.com/GhaylStack/ghayl-studio/pull/2) targets `build/initial-foundation` at `8b91796`. Work stays on `codex/studio-release`. The coordinator owns the separate [scope matrix](https://github.com/GhaylStack/ghayl-studio/pull/1) and release gates.

- `6257894` generated 2,995 detached files from pinned 1.1.0 and built the handbook.
- `6878823` restored the solution before EF and moved scope filtering ahead of paging.
- `c6f3732` added the designer, scoped registers, review comparison and revision checks. Windows QA reported 10/10 Workflows unit tests for this SHA. Chromium passed 14/14 mocked checks on Linux.
- `344320a` generated migration 20261213112713_ProductStudioRecords and updated guides. The next change normalizes only the two partial class declarations. Both generation paths preserve the migration attribute.
- Resume with `python3 scripts/prepare-migrations.py`, `python3 .github/scripts/check-product.py` and the commands in [test evidence](docs/TEST-EVIDENCE.md). No release or deployment authorized here.

أبلغ فريق Windows بنجاح عشرة اختبارات وحدة للنسخة `c6f3732`. يلزم التحقق من النسخة الأخيرة بعد تعديل اسم فئة الترحيل. تبقى بوابات الإصدار لدى المنسق.

## Resume from 0b19aef · review only

The normalized migration was pushed in `b62b5a3`. The final code commit `0b19aef` fixes the indexed audit assertion. The full Release build passed with warnings as errors, EF reports no pending model changes and 105 selected .NET tests passed. The serial Chromium suite passed 14/14. An authenticated live draft survived PostgreSQL and API restart after the test harness refreshed Docker’s random port. See [exact results](docs/TEST-EVIDENCE.md) and [remaining gates](RELEASE-CHECKLIST.md).

Next run on a clean Windows host with Linux containers and trusted Docker package sources, then repeat on Linux. Start with `dotnet restore src/GhaylStudio.slnx` and `dotnet build src/GhaylStudio.slnx -c Release --no-restore -warnaserror`. Use `.\run-local.cmd` or `bash run-local.sh`. Do not disable TLS or substitute the test images for serviced release images. Check readiness, independent approval, unit and reader denials, login/logout, restored audit and attached objects. The production target, billing and release are coordinator-owned. No branch workflow runs were observed for the draft.

اجتاز البناء الأخير واختبارات .NET المحددة والمتصفح بالتتابع. نقطة الاستئناف هي التشغيل النظيف في Windows وLinux مع مصادر حزم موثوقة داخل Docker، ثم التحقق من رحلة الاعتماد والجلسات والمرفقات والتدقيق بعد الاستعادة. لم تُدمج التغييرات ولم تُنشر.


## Windows checkpoint · ce44a1d

Release build, 11/11 unit, 64/64 architecture, 4/4 product HTTP and 106/106 additional HTTP tests passed. Chromium mocked suite, 16 passed. Connected login passed in both languages. See [test evidence](docs/TEST-EVIDENCE.md). Resume with clean Windows startup, data-preserving recovery, paired off-host recovery and remaining scope scenarios. Keep the draft open.

## Windows acceptance cycle 3

- 5d7296c batches authorization checks, removes private columns from shared pages, protects internal field values and pins entries to the active approved path.
- 1e0d858 and aff38ef add HTTP reference boundaries, browser regression, load replay and bilingual instructions. [Acceptance](docs/ACCEPTANCE.md) tracks each launch criterion. [Results](docs/QA-CYCLE-3.md) include 1,500 validated reads, p95 140.06 ms, 12 live role journeys, restart and recovery.
- Manual accessibility review and clean-host/off-host recovery remain open. Retain the earlier Linux workload result for comparison. No merge, deployment or stable publication.

## 38edcec · tenant-bound permission cache

Verified the scoped loader with 21 integration tests, 11 unit tests and 64 architecture tests. The populated recovery on aff38ef matched 72 table digests and one private object. See [details and rollback impact](docs/TEST-EVIDENCE.md). Continue with independent-host recovery, clean installations and manual accessibility review. The current CI allocation issue remains external.

## Theme lifetime review · c2f8407

Workflows.Tests 11 · Architecture.Tests 64 · Integration.Tests 36. Verified both theme loaders after request disposal and checked tenant boundaries. See [test evidence](docs/TEST-EVIDENCE.md) for reproduction. Keep the remaining operational gates open.

## Accessibility follow-up · 01a5f01

The expanded live review found and corrected bright primary buttons, weak focus outlines and a clipped desktop outline. [ST-11](docs/ACCEPTANCE.md) now has local evidence for all twelve combinations. [Results and commands](docs/TEST-EVIDENCE.md#studio-keyboard-and-contrast-review) distinguish the injected failure, keyboard automation and screenshot review from the remaining human assistive technology check.

## 2026-12-14 · Preview keyboard safety

At 6f5f06c, Enter inside preview adds a local row even when a draft is ready to save. The [19 passing browser checks](docs/TEST-EVIDENCE.md#studio-preview-keyboard-isolation) include explicit Save payload verification and immediate focus contrast. The regenerated handbook includes current register rules and a bilingual human screen-reader procedure. Speech verification and ST-10 remain open.

## 2026-12-14 · Verified schema transfer and approved choices

Source 36df9b5 adds signed format 1 promotion to a separate local draft with provenance, independent review, bounded PostgreSQL and HTTPS option snapshots. [Evidence](docs/TEST-EVIDENCE.md#verified-transfer-and-approved-choices) covers 14 unit, 64 architecture, 9 Docker HTTP and 21 mocked browser cases. Operator deployment checks are open. See the [English](docs/en/deployment.md) and [Arabic](docs/ar/deployment.md) setup guides. No stable release or production deployment.
