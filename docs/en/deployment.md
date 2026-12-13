# Deployment

Rehearse a database upgrade on disposable tenant copies before considering a rollout.

## Migration review

`WorkflowsDbContext` · `ProductStudioRecords` · `src/Host/GhaylStudio.Migrations.PostgreSQL/Workflows`

The preparation workflow generates the migration via scripts/migration-plan.json. Review the resulting SQL and model snapshot before deployment.

Back up the tenant catalog and every affected tenant database. Test a restore with matching application binaries. Keep secrets in the deployment secret store. Run the one-shot migrator with DDL privileges and the API with a separate restricted identity.

```sh
dotnet run --project src/Host/GhaylStudio.DbMigrator -c Release -- apply
dotnet run --project src/Host/GhaylStudio.DbMigrator -c Release -- list-pending
```

## Verification and rollback

Run the migrator again and verify no pending migrations. Review role grants before testing.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

Design a text field and a date field, get independent approval and verify that an incomplete entry is rejected.

If verification fails, stop writes. Preserve current data, reconcile changes after the backup and restore the matching application and database versions. Compare tenant record counts and access checks before reopening.

## Rehearsal on disposable databases

With an operator-managed PostgreSQL service file, use a separate empty destination. Repeat for the catalog and every tenant database. Restrict backup access and encrypt retained copies.

```sh
pg_dump --format=custom --file=studio.dump "service=studio_source"
pg_restore --exit-on-error --no-owner --dbname="service=studio_empty" studio.dump
```

Compare tenant-scoped counts and a digest of ordered identifiers, field JSON and workflow decisions before and after. Point a separate test instance at the restored database and isolated object storage. Verify attachments, session expiry and both positive and negative reads. Check /health/live and /health/ready. Interrupt database access only on the disposable instance and require readiness to fail. Review logs for data exposure. Never use a schema downgrade to undo operational writes.
