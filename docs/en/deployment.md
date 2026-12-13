# Deployment

Rehearse a database upgrade on disposable tenant copies before considering a rollout.

## Migration review

`WorkflowsDbContext` · `ProductStudioRecords` · `src/Host/GhaylStudio.Migrations.PostgreSQL/Workflows`

The preparation workflow generates the migration via scripts/migration-plan.json. Review the resulting SQL and model snapshot before deployment.

Back up the tenant catalog and every affected tenant database. Test a restore with matching application binaries. Keep secrets in the deployment secret store. Run the one-shot migrator with DDL privileges and the API with a separate restricted identity.

```sh
dotnet run --project src/Host/GhaylStudio.DbMigrator -c Release
```

## Verification and rollback

Run the migrator again and verify no pending migrations. Review role grants before testing.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

Design a text field and a date field, get independent approval and verify that an incomplete entry is rejected.

If verification fails, stop writes. Preserve current data, reconcile changes after the backup and restore the matching application and database versions. Compare tenant record counts and access checks before reopening.
