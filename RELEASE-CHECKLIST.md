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
- [ ] Load test on representative data. Proposed acceptance at 20 concurrent users for 10 minutes is p95 under 500 ms for a scoped page and zero unexpected errors. Validate separately from a single-user smoke test.
- [ ] Rehearse per-tenant restore including attachment objects and a stopped database readiness failure. Retain restricted evidence of counts and audit integrity.
- [ ] Complete dependency, redistribution and operations review, including base images. No public artifacts, tags or deployments from this branch.

[Results and commands](docs/TEST-EVIDENCE.md) · [Resume](PROGRESS.md) · [نطاق الاستخدام](docs/ar/product.md)


## Windows review · ce44a1d

- [x] Release build, both clients, scoped tests, authenticated bilingual smoke and isolated database inventory restore. [Evidence](docs/TEST-EVIDENCE.md)
- [ ] Confirm clean-host startup, full P0/P1 journeys, production recovery, off-host recovery, accessibility, performance and CI at the final candidate.
