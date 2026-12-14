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

## Enable Studio transfer and lookups

Everything here is disabled without operator settings. For each approved unit, use the prefix `Studio:Units:<unit UUID>:` with ASP.NET configuration. Replace colons with double underscores in environment variables. Set `Tenant` to the authenticated tenant ID and `Environment` to a short unique environment alias. Store sensitive material only in a protected server-side provider. Use different keys per origin. Revoke access by removing the pin or source and restarting the affected deployment.

- **Signing environment.** Generate an ECDSA P-256 key pair offline. Set `SigningKey` to base64 DER PKCS#8 private key material in the source unit only. Exchange the public key out of band and verify its fingerprint.
- **Destination.** Set `TrustedOrigin` to the exact source environment alias, `TrustedUnit` to its UUID and `VerifyKey` to base64 DER SubjectPublicKeyInfo. The tenant must match and the environment must differ. A unit trusts one origin. Validate a draft before retiring the old origin key. Bundles use format 1, SHA-256 and a fixed-width ECDSA signature over the payload bytes. Keep the payload under 128 KiB and the JSON file under 180000 bytes.
- **PostgreSQL.** Under the same unit prefix set `Sources:zones:Kind` to `Postgres` and `Sources:zones:ConnectionName` to an approved connection alias. Provide `ConnectionStrings:<alias>` separately with a dedicated read-only account, TLS VerifyFull and access only to the curated view `studio_lookup.options(tenant_id text, unit_id uuid, code text, label_en text, label_ar text)`. Use a dedicated test database for loopback. The fixed SELECT binds tenant and unit in a read-only transaction. No caller may set query text.
- **HTTPS.** Set `Sources:zones:Kind` to `Https`, `Sources:zones:Endpoint` to an approved HTTPS DNS URL without query, credentials or fragment, and `Sources:zones:Address` to its approved public IPv4 address. Use a dedicated public catalog per unit, with no secrets or personal data. Restrict egress to that IP on 443. The client connects directly to the pin with normal certificate and hostname verification, disables redirects, cookies and proxies and sends only a fixed GET. Require HTTP 200 and application/json, at most 32768 bytes, an array of objects each containing only `key`, `english` and `arabic`.

Choose distinct aliases per source. Return 2–20 unique bilingual options within six seconds. Operators must audit source data and restrict network access independently. No polling or background transfers occur. Verify disabled access, a wrong source key, a revoked unit grant, oversized responses and a repeated import before enabling production access.
