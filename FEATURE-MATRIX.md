# Ghayl Studio | Release scope and acceptance

يستطيع المصمم في النسخة الأولية تعريف ١ إلى ١٢ حقلًا إلزاميًا من نوع نص أو تاريخ وربط الإدخال بمسار اعتماد. يقتصر نطاق التطبيق المستهدف على نموذج وسجل داخليين. لم تثبت اختبارات القبول بعد.

## Evidence and user needs

An operations lead needs an equipment register that operators can keep using while a publisher reviews a revision. The Intake overlay describes independent forms with 1–12 required text or date fields, bilingual preview and same-unit workflow entries. ListIntakesQueryHandler takes 100 approved definitions before checking unit grants. A general page designer, arbitrary code, unrestricted SQL and destructive rollback are outside launch scope.

The following vendor documentation was consulted on 2026-12-13. Capabilities are documented by vendors. The last column is our design judgment. No competitor runtime was evaluated or component adopted.

| Official source | Task and interaction | Setup, operation and integration | Ghayl decision |
| --- | --- | --- | --- |
| [Appsmith first app](https://docs.appsmith.com/getting-started/tutorials/build-your-first-app) | Builders inspect query results in a table widget | The tutorial connects a PostgreSQL datasource and binds fetched data | Show field-to-column mapping with a built-in collection |
| [Budibase screens](https://docs.budibase.com/docs/screens) and [roles](https://docs.budibase.com/docs/user-roles) | Builders generate form or table layouts | Select a datasource and grant workspace and app access to screens and data | Generate both views together and check data permissions on the server |
| [ToolJet version review](https://docs.tooljet.com/docs/development-lifecycle/release/compare-versions/) | Reviewers compare screens side by side and request changes | Pro integrates review decisions with release control | Compare schema changes in the existing approval inbox |

## First release

P0 and P1 are required for launch. P2 is deferred. This extends the [research scenarios](docs/research/competitors.md). Partial means related source exists at `8b91796` and the criterion still needs proof. Planned means additional work is required. Test status refers to the complete acceptance scenario at that baseline.

| Feature | Problem | Priority | Decision | Implementation target | Acceptance scenario | Source / test status |
| --- | --- | --- | --- | --- | --- | --- |
| Typed form designer | Inconsistent values | P0 | Adopt | Keep 1–12 fields. Add stable IDs, choice keys, required flags, order and labels in both languages. Validate server-side | Reject duplicate IDs, malformed dates, unknown options, missing translations and extra values on direct writes. Text 00017 survives reload | Partial / unverified |
| Draft and publication | Unreviewed edits affect staff | P0 | Adopt | Separate mutable draft from immutable releases. Bind review to revision. Record actor and time | Deny self-publication and stale release. Edit draft while operators use v1. Concurrent release attempts publish once | Partial / unverified |
| Role and unit boundaries | Hidden forms crowd out eligible results | P0 | Adopt | Separate builder, publisher, operator and reader. Filter grants before cursor paging across forms and rows | Insert 101 newer inaccessible forms. Authorized earlier form remains discoverable. Readers cannot open drafts, write or infer foreign counts | Partial / unverified |
| Generated form and register | Each new register needs a bespoke page | P0 | Adopt | Generate entry and searchable table from the same schema. Save rows against release IDs with revision checks | Add an asset, restart, search by code and update condition. Reject a competing stale edit. Render values as text | Partial / unverified |
| Process binding | Entries bypass approval | P0 | Adopt | Preserve native Workflows binding to an active same-unit path, schema version and actor-scoped submission key | Reject foreign, inactive or mismatched routes. Concurrent identical entries with one key yield one workflow. Altered retry conflicts | Partial / unverified |
| Preview and sample rows | Demonstrations alter production | P0 | Adopt | Isolate sample data and mirror Arabic and English layouts using shared keys | Preview long labels and mixed-direction codes. Submit a sample. No live row, task or notification appears | Partial / unverified |
| Revision compatibility | Renaming a field loses data | P0 | Adopt | Map by permanent ID. Reissue compatible historical layouts as a new release | Rename and reorder in v2, edit a row, then restore v1 layout. Keep all values. Block removal and type changes | Planned / unverified |
| Review and row policies | Review misses a newly exposed value | P1 | Adopt | Show side-by-side changes and role preview. Apply row and field policies before conditional display | Reader preview and actual reader agree. Hidden values absent from payloads and search. Unresolved review blocks publication | Planned / unverified |
| Related collections and templates | Teams recreate location lists | P1 | Adopt | Offer a reusable register schema and scoped lookup fields with additive migration checks | Instantiate twice with distinct IDs and no copied rows. Reject inaccessible references and unsafe required-field additions | Planned / unverified |
| External integration and promotion | Multi-environment deployment | P2 | Defer | Version export bundles, isolate credentials and explicitly configure outbound adapters | Reject modified bundles, deny unauthorized destinations and recover a failed import without partial publication | Deferred / untested |
| Installation and recovery | Unrecoverable writes | P0 | Adopt | DbMigrator, private backups, readiness check and tenant-safe logs | Install on clean Linux and Windows hosts, migrate twice, restore to an isolated host, compare records and audit events, fail readiness on lost database | Pending / unverified |
| Arabic and English journey | Direction changes and narrow layouts hide actions | P1 | Adopt | Dashboard, localized errors, licensed Tajawal, logical focus order and reduced motion | Complete the core journey with keyboard at 360, 768 and 1440 px, RTL and LTR, light and dark. Verify visible focus, contrast, empty, loading and failure states | Partial / unverified |

## Evidence required

Start with [IntakeTests](src/Tests/Workflows.Tests/IntakeTests.cs) and [StudioRecordTests](src/Tests/Integration.Tests/Tests/Workflows/StudioRecordTests.cs). Confirm nonzero executed tests for `WorkflowTests.Studio_` using real HTTP and PostgreSQL. The baseline browser spec uses mocked HTTP. Repeat the journey against live services with separate users, units, organizations and tenants. Include session refresh, expiry, logout and direct API denial. Record the candidate SHA, environment, commands, counts, failures and artifacts in [TEST-EVIDENCE](docs/TEST-EVIDENCE.md).

[Current behavior](docs/en/product.md) · [النطاق الحالي](docs/ar/product.md) · [Limits](KNOWN-LIMITATIONS.md)

## Initial validation · 2026-12-13

Baseline commit 8b91796197423abc6713907752c500dc62922a1f

GitHub blocked runner allocation due to account payment or spending limits. No tests ran. Review billing before retrying.

- [Product CI](https://github.com/GhaylStack/ghayl-studio/actions/runs/49101442514) · attempt 1 · failure
- [Prepare foundation](https://github.com/GhaylStack/ghayl-studio/actions/runs/49101442460) · attempt 1 · failure

تعذّر بدء المهام بسبب الفوترة. لم تُنفَّذ اختبارات التطبيق في هذه التشغيلات. راجع [معايير القبول](FEATURE-MATRIX.md) قبل اعتماد الإصدار.

[Independent Windows checks by commit](WINDOWS-VERIFICATION.md) · [Implementation review](https://github.com/GhaylStack/ghayl-studio/pull/2)
