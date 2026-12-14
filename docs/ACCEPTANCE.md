# Studio acceptance · private review

[Scope at 6e4eacc](https://github.com/GhaylStack/ghayl-studio/blob/6e4eacc1d2bde326bed67fb62b93c46a87082e60/FEATURE-MATRIX.md) · [test inventory](TEST-EVIDENCE.md) · [remaining release gates](../RELEASE-CHECKLIST.md)

Each row covers its stated criterion. “Proved” applies to the recorded fixture only. “Implemented needing acceptance” identifies evidence still needed. “Needs implementation” and “externally blocked” distinguish code gaps from unavailable infrastructure. The P2 extension below covers standalone schema promotion and approved choice snapshots. Arbitrary queries, URLs and external write actions remain outside this scope.

| ID | Priority | Criterion | Status | Remaining work | Owner | Tested SHA | Evidence path | Blocker |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ST-01 | P0 | Reject duplicate field IDs, missing labels, malformed dates, invalid keys and extra values. Retain text 00017 | Proved | Repeat at release candidate | Workflows | 5d7296c | [Typed field HTTP test](../src/Tests/Integration.Tests/Tests/Workflows/StudioReleaseTests.cs) | None |
| ST-02 | P0 | Independent publication, active v1 during revision, actor and time, concurrent and stale rejection | Proved | Repeat at release candidate | Workflows | 5d7296c | [Publication race](../src/Tests/Integration.Tests/Tests/Workflows/StudioRecordTests.cs) and [path checks](../src/Tests/Integration.Tests/Tests/Workflows/StudioReleaseTests.cs) | None |
| ST-03 | P0 | Scope before paging past 101 unauthorized forms. Deny reader drafts, writes and foreign counts | Proved | Repeat at release candidate | Organizations | 5d7296c | [Scope and cursor cases](../src/Tests/Integration.Tests/Tests/Workflows/StudioRecordTests.cs) and [grant revocation](QA-CYCLE-2.md) | None |
| ST-04 | P0 | Generate form and searchable register. Restart, correct, reject stale edits, display literal text | Proved | Repeat at release candidate | Dashboard | aff38ef | [Register](QA-CYCLE-3.md) | None |
| ST-05 | P0 | Pin active same-unit path and release. Reject substitutions and altered retries. Collapse identical concurrent writes | Proved | Repeat at release candidate | Workflows | 5d7296c | [Route and retry cases](../src/Tests/Integration.Tests/Tests/Workflows/StudioReleaseTests.cs) | None |
| ST-06 | P0 | Bilingual sample and mixed codes without live writes, tasks or notifications | Proved | Repeat at release candidate | Dashboard | aff38ef | [Preview](QA-CYCLE-3.md) | None |
| ST-07 | P0 | Retain values through reorder, rename, edit and restored layout. Reject removal and type changes | Proved | Repeat at release candidate | Workflows | 5d7296c | [Revision and field keys](../src/Tests/Integration.Tests/Tests/Workflows/StudioReleaseTests.cs) | None |
| ST-08 | P1 | Compare releases, enforce review and row scope. Exclude protected fields from register, reader preview and search | Proved | Repeat at release candidate | Dashboard | aff38ef | [Hidden values](../src/Tests/Integration.Tests/Tests/Workflows/StudioReleaseTests.cs) | None |
| ST-09 | P1 | Two fresh templates without copied rows, scoped references and safe additive migrations | Proved | Repeat at release candidate | Workflows | 1e0d858 | [Templates](QA-CYCLE-3.md) | None |
| ST-10 | P0 | Clean Linux and Windows installation, repeat migrations, private independent recovery, compare audit and rows, fail readiness on DB loss | Externally blocked | Rehearse on separate clean systems and restore objects off host | agent_studio / Operations | ce44a1d, 5d7296c, aff38ef | [Migrations](TEST-EVIDENCE.md) and [recovery](QA-CYCLE-3.md) | No clean host pair or independent recovery target provisioned |
| ST-11 | P1 | Arabic and English keyboard journeys at 360, 768, 1440 px in both themes. Focus, contrast, failure and loading | Proved | Separate human screen-reader release check | agent_studio / Accessibility QA | aff38ef, 01a5f01, 6f5f06c | [Preview keyboard isolation](TEST-EVIDENCE.md#studio-preview-keyboard-isolation), [Live journey](QA-CYCLE-3.md) and [keyboard and contrast review](TEST-EVIDENCE.md#studio-keyboard-and-contrast-review) | None for the local criterion |
| ST-PERF | P0 | 20 scoped readers, 10 minutes, 100 records per response, p95 below 500 ms with zero errors | Proved | Reproduce Linux resource limits separately | Performance QA | 5d7296c | [Report](QA-CYCLE-3.md) and [1,500 timings](qa-register-times.csv) | None on Windows |

The tested code is identified by source revision. See [build provenance and environment](QA-CYCLE-3.md) for the initial binary metadata, later checks and limitations. ST-PERF is the checklist performance gate in addition to the eleven scope rows.

## Extension acceptance

| ID | Priority | Criterion | Status | Remaining work | Owner | Tested SHA | Evidence path | Blocker |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ST-12 | P2 | Signed standalone schema transfer, source pin, distinct scoped units, retry, provenance and independent approval | Proved | Rehearse on separate deployed hosts with operator-owned keys | Workflows | 36df9b5 | [Local evidence](TEST-EVIDENCE.md#verified-transfer-and-approved-choices) | None for the two-environment fixture |
| ST-13 | P2 | Fixed read-only PostgreSQL choice query with unit and tenant predicates, builder scope and bounded snapshots | Proved | Validate the dedicated account on deployment | Workflows | 36df9b5 | [PostgreSQL evidence](TEST-EVIDENCE.md#verified-transfer-and-approved-choices) | None for the disposable fixture |
| ST-14 | P2 | Approved HTTPS choice source with pinned peer, strict JSON and transport limits | Implemented needing acceptance | Verify certificate and egress behavior against an approved operator-owned endpoint | Operations | 36df9b5 | [Offline checks](TEST-EVIDENCE.md#verified-transfer-and-approved-choices) | External traffic excluded from this review |
