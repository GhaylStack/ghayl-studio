# Ghayl Studio · 2026-12-13

[Draft PR 2](https://github.com/GhaylStack/ghayl-studio/pull/2) targets `build/initial-foundation` at `8b91796`. Work stays on `codex/studio-release`. The coordinator owns the separate [scope matrix](https://github.com/GhaylStack/ghayl-studio/pull/1) and release gates.

- `6257894` generated 2,995 detached files from pinned 1.1.0 and built the handbook.
- `6878823` restored the solution before EF and moved scope filtering ahead of paging.
- `c6f3732` added the designer, scoped registers, review comparison and revision checks. Windows QA reported 10/10 Workflows unit tests for this SHA. Chromium passed 14/14 mocked checks on Linux.
- `344320a` generated migration 20261213112713_ProductStudioRecords and updated guides. The next change normalizes only the two partial class declarations. Both generation paths preserve the migration attribute.
- Resume with `python3 scripts/prepare-migrations.py`, `python3 .github/scripts/check-product.py` and the commands in [test evidence](docs/TEST-EVIDENCE.md). No release or deployment authorized here.

أبلغ فريق Windows بنجاح عشرة اختبارات وحدة للنسخة `c6f3732`. يلزم التحقق من النسخة الأخيرة بعد تعديل اسم فئة الترحيل. تبقى بوابات الإصدار لدى المنسق.
