# Ghayl Studio | منشئ التطبيقات الداخلية

## Generated registers · 14 December 2026

[Budibase screens](https://docs.budibase.com/docs/screens) describes generating a table or form from a data source. Studio uses the approved form definition to populate the search selector. The server resolves a selected key against the public fields on each entry before counting matches. This supports renamed columns while excluding protected values. No competitor runtime was tested.

تشرح وثائق Budibase توليد جدول أو نموذج من مصدر بيانات. يستمد ستوديو قائمة أعمدة البحث من النموذج المعتمد، ويتحقق الخادم من تطابق المفتاح مع حقول السجل الظاهرة قبل حساب النتائج. يحافظ ذلك على البحث بعد تغيير اسم العمود ويستبعد القيم المحجوبة. اقتصرت المقارنة على الوثائق.

## Product decision

An operations lead needs a working internal register without waiting for a custom application. A publisher needs to inspect the proposed changes. Staff need a stable data-entry screen while the builder experiments. Start with a schema that produces a real form and searchable table, then make publication a deliberate, reversible action.

## Competitive evidence

The middle column describes official documentation. The final column and release plan are proposals. No runtime or comparative usability testing was performed.

| Official source | Documented behavior | Decision for Studio |
| --- | --- | --- |
| [Appsmith first app](https://docs.appsmith.com/getting-started/tutorials/build-your-first-app) | The tutorial connects PostgreSQL, fetches data and displays query results in a table widget. | Make the connection from source field to table column inspectable. Begin with a built-in collection and explicit typed bindings. |
| [Budibase screens](https://docs.budibase.com/docs/screens) and [roles](https://docs.budibase.com/docs/user-roles) | A datasource can generate form or table screens. App roles govern access to screens and data. | Generate a useful screen pair immediately. Authorize data operations server-side even if a button is hidden. |
| [ToolJet version comparison and review](https://docs.tooljet.com/docs/development-lifecycle/release/compare-versions/) | The Pro feature compares screens side by side and records review decisions before release. | Separate draft and published versions from the first release. Show a compact change summary before publication. Add reviewer gates later. |

## Feature priorities

| Priority | Builder and runtime | Governance and exit criterion |
| --- | --- | --- |
| P0 | Define text, date and choice fields. Set bilingual labels, required flags and order. Generate form and searchable table. Preview with sample rows and publish. | Distinguish builder, publisher, operator and reader permissions. Pin immutable releases. Preserve data across label and order changes. |
| P1 | Related collections, conditional visibility, reusable templates, per-role preview and side-by-side changes. | Add independent review, row policies and explicit additive migration checks. Prevent field visibility conditions from leaking protected values. |
| P2 | External SQL and HTTP data sources, environment promotion, verified export bundles and optional workflow actions. | Isolate credentials, enforce server-side query and network policies and test recovery from partial deployments. Require explicit configuration for external traffic. |

## Proposed release and acceptance tests

These targets describe the research roadmap. See [the current English scope](../en/product.md) or [النطاق الحالي](../ar/product.md) for implementation and validation status.

A facilities coordinator creates an equipment register with asset ID, location, inspection date and condition. A publisher releases it to operators who add and edit records. Readers can search. A second release changes a label and field order while existing records stay accessible.

1. Create the register in a blank workspace. Generate a form and table from one schema. Reject duplicate field IDs, unresolved bindings, unsupported types and missing required translations before publication.
2. Save a sample row in preview. Confirm the live collection is unchanged. A builder without publish permission cannot release through the API. A reader cannot access a draft by version ID.
3. Publish revision 1. Create an asset through the generated form. After restart, find it in the generated table and update its condition. Reject invalid dates and unknown choices on direct writes. Keep identifiers such as 00017 as text.
4. Enforce read-only access on direct update requests. Prevent another organization from reading records, schema definitions or counts. Treat labels and submitted values as plain text. Accept no executable expressions.
5. Rename and reorder a field in draft. The published app still serves revision 1. Reject publication from a stale editor. Publish revision 2 and confirm the same stored values resolve through stable field IDs.
6. Restore revision 1 for this presentation-only change. Keep all row edits and record the release actor, time and revision. Block destructive type changes and field removal until an explicit migration path exists.

## Arabic, English and local operation

Preview Arabic and English using the same data and field IDs. Mirror form layout and logical keyboard flow, keep asset codes in isolated left-to-right spans and store choice keys independently of translated labels. Validate narrow screens with long Arabic labels. Bundle fonts and assets locally so the register can be built and operated on disconnected infrastructure.

## Dependencies and limits

The runtime needs durable schema versions, transactional publication and an authenticated organization boundary. A draft should use isolated sample data unless an administrator explicitly grants live access. Limit the first release to supported field types and generated layouts. No arbitrary code execution, unrestricted SQL or promises of rollback after destructive schema changes.

Implement the schema, renderer and editor independently. No competitor code, icons, templates or enterprise modules are proposed. Check the precise repository license, edition boundaries and embedding rights before adopting any future dependency. A documented paid feature confers no redistribution rights.

## Documentation review · 2026-12-13

Reopened the three vendor guides linked above. Appsmith’s PostgreSQL query and Table example informed the visible mapping from one field key to one column. Budibase’s generated screens informed the shared input and table definition. ToolJet’s Pro comparison and release review informed the side-by-side view in the existing workflow inbox. Studio uses its own implementation. No vendor runtime was tested or incorporated. The initial review excluded external connectors and arbitrary layouts. The December 14 extension adds operator-approved read-only choice sources and verified standalone schema promotion. Arbitrary layouts and external writes remain out of scope.
