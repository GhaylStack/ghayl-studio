# Ghayl Studio · Release checklist | قائمة التحقق

Private review only. The coordinator owns release, distribution and deployment. No green release decision has been made.

هذه نسخة خاصة للمراجعة. يتولى المنسق بوابات الإصدار والتوزيع والنشر. لا يُعدّ اجتياز اختبار جزئي إذنًا بالإطلاق.

## Source and product

- [x] Isolated branch and [draft review](https://github.com/GhaylStack/ghayl-studio/pull/2) against the requested foundation.
- [x] Preserve upstream LICENSE, NOTICE, third-party notices, attributed Finbuckle sources, fonts and Tajawal OFL.
- [x] Read Appsmith, Budibase and ToolJet documentation and the [coordinator’s scope](https://github.com/GhaylStack/ghayl-studio/pull/1).
- [x] Generate the detached application and additive Studio migration. Preserve ID 20261213112713_ProductStudioRecords.
- [x] Build both web clients, lint with zero errors, check both languages and render the handbook.
- [x] Run Workflows unit tests on Linux. Windows unit evidence covers the earlier commit only.

- [x] Build the complete Release solution with warnings as errors, confirm EF snapshot parity and verify 105 selected .NET results.
- [x] Run Chromium in both languages and themes. Confirm a real API draft persists after restart.
- [x] Rehearse repeated migration and same-host database restore, verify digest equality and readiness on lost database access.

## Required before an official release

- [ ] Coordinator confirms candidate SHA, hosted checks and Windows Docker startup. Historical runner allocation failed. No billing or gate changes.
- [ ] Reproduce a clean Aspire startup with the serviced Dockerfiles and trusted package sources on Linux and Windows.
- [ ] Exercise role-based journeys against live clients and services, including authorized corrections, expired sessions, attachment access and denial across tenants.
- [ ] Verify keyboard-only use, focus visibility, contrast, reduced motion and mixed direction with a screen reader. Browser simulation alone cannot close this gate.
- [x] [Windows scoped register load](docs/QA-CYCLE-3.md) passed for 20 concurrent readers over 10 minutes. 1,500/1,500 validated, p95 140.06 ms, zero unexpected errors. The separate Linux investigation remains open.
- [ ] Rehearse per-tenant restore including attachment objects and a stopped database readiness failure. Retain restricted evidence of counts and audit integrity.
- [ ] Complete dependency, redistribution and operations review, including base images. No public artifacts, tags or deployments from this branch.

[Results and commands](docs/TEST-EVIDENCE.md) · [Resume](PROGRESS.md) · [نطاق الاستخدام](docs/ar/product.md)


## Windows review · ce44a1d

- [x] Release build, both clients, scoped tests, authenticated bilingual smoke and isolated database inventory restore. [Evidence](docs/TEST-EVIDENCE.md)
- [ ] Confirm clean-host startup, full P0/P1 journeys, production recovery, off-host recovery, accessibility, performance and CI at the final candidate.

## Cycle 3 · [criterion-level acceptance](docs/ACCEPTANCE.md)

- [x] Live independent review, restart and correction, 12 language/width/theme combinations, two independent template publications and sampled contrast.
- [x] Restore a logical backup to a second network-isolated PostgreSQL container on the same host and compare records and workflow decisions per tenant.
- [ ] Validate clean hosts, off-host data and object recovery, manual assistive technology and focus traversal, and the final candidate in hosted CI. Repeat the original Linux load conditions and investigate cancellation noise if it recurs.

## Local follow-up

- [x] 38edcec Release, tenant and permission cache regressions and Studio HTTP tests. [Evidence](docs/TEST-EVIDENCE.md)
- [x] aff38ef populated downgrade impact and paired restore on the same machine, with audit digests and a private attachment.
- [ ] Repeat the matching restore on an independent host. Keep the installation, manual accessibility and exact-commit CI gates open.

- [x] Theme lifetime review · c2f8407. Release compiled with zero warnings. Passed the scoped product, tenant, permissions and cache-lifetime tests. [Evidence](docs/TEST-EVIDENCE.md)

## Studio keyboard and contrast · 01a5f01

- [x] [ST-11 local review](docs/TEST-EVIDENCE.md#studio-keyboard-and-contrast-review) covered 12 combinations, focus traversal, loading, failure, retry, empty state and contrast. Both clients built and linted with zero errors. Chromium passed 25/25.
- [ ] Keep the human screen-reader and assistive technology review open before release.

## Studio exchange · 36df9b5

- [x] [Local gates](docs/TEST-EVIDENCE.md#verified-transfer-and-approved-choices) passed for signed draft transfer, unit isolation, read-only PostgreSQL, offline HTTPS policy, bilingual UI and handbook regeneration.
- [ ] Before enabling, rehearse separate deployments, key rotation, least-privilege SQL and live certificate/egress checks with an approved fixture. Keep each source disabled until verified.
