# Architecture

The tenant dashboard calls versioned ASP.NET Core endpoints in one modular application.

## Request path

1. `/studio` → `clients/dashboard/src/pages/studio/page.tsx`
2. `GET /api/v1/workflows/studio` · `POST /api/v1/workflows/studio`
3. `src/Modules/Workflows/Modules.Workflows` → `WorkflowsDbContext` → PostgreSQL 18.7

Use a request UUID in the requestId query parameter to read one authorized record. · `GET /api/v1/workflows/studio?published=true`

## Permissions and storage

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

Use a requester with an active unit grant and a separate reviewer with `Permissions.Workflows.Approve` on an active approval path.

The product record and workflow request share a transaction and a tenant-scoped reference. A submission key identifies an intended draft. An identical retry reuses its identifier. A modified retry conflicts.

The API and DbMigrator share module registration. Apply migrations through DbMigrator. Use Contracts for cross-module references.

[GitHub](https://github.com/GhaylStack/ghayl-studio/tree/preview/src/Modules/Workflows) · [Development](development.md)
