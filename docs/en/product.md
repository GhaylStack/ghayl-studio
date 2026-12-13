# Ghayl Studio | Approved internal forms

## Try the first workflow

Open `/studio` in the organization dashboard with `Permissions.Workflows.Request` and an active unit grant. Use synthetic data during evaluation.

1. A builder with both Request and ManageDefinitions in the unit chooses Design a form. Create 1–12 required text or date fields with distinct English and Arabic labels. Inspect the preview in both languages.
2. Use the subject as a public form title within the unit. Choose a path that prevents self-approval. Save and submit. Another eligible reviewer approves publication.
3. A requester in that unit selects the approved form, fills the generated fields and saves an entry against an active path in the same unit. The server checks labels, order, field types and required values against the approved schema.

Filter the latest 100 personal records on the page. Open a record for attachments, decisions and the pinned path version. The server checks workflow access on detail reads.

## API and persistence

- POST `/api/v1/workflows/studio` accepts `CreateIntakeCommand` and returns a workflow request UUID. Supply a unique submission key for each intended draft. An identical retry by the same tenant and requester returns the existing ID. A changed payload conflicts.
- GET `/api/v1/workflows/studio` lists personal records. Pass `?requestId=<UUID>` for a single authorized record. Use `?published=true` for approved form definitions in authorized units.
- `Modules.Workflows/Features/v1/CreateIntake/` writes the Intake and workflow request under the same transaction. The record ID is the workflow source ID. The tenant and request IDs form a composite foreign key. Workflow decisions use an expected revision.

## Deployment and verification

The integration script updates the generated Workflows module, its context and dashboard. Generate and inspect `ProductStudioRecords` using `scripts/migration-plan.json` before deployment. Back up the affected tenant databases, then use DbMigrator on disposable tenants. Check repeat migration and restoration before rollout. Restore application and database together if rollback is needed.

`IntakeTests.cs` covers input validation. `StudioRecordTests.cs` covers concurrent retries, conflicting payloads, reserved source identifiers and cross-tenant denial. `tests/workflows/studio.spec.ts` uses mocked HTTP responses. The scripts passed repeat-application checks on renamed source excerpts. Client syntax was parsed. Compilation, migrations, integration and browser runs require separate CI evidence.

## Boundaries

Approved schemas stay available through the published query, which inspects the latest 100 approved forms in the tenant before unit checks. The builder creates independent schemas. Schema edits, rollback, arbitrary code, external databases and a drag-and-drop layout editor remain future work.

[Competitor research and proposed roadmap](../research/competitors.md)
