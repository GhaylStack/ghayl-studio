# Studio QA cycle 3 · 2026-12-13

## Register workload

The baseline in [cycle 2](QA-CYCLE-2.md) missed the proposed 500 ms p95 target at 2,727 ms on Linux with four CPUs and concurrent browser work. This cycle used an existing Windows workstation, a Release API in Development with `DOTNET_PROCESSOR_COUNT=4`, a local development certificate and separate disposable Docker services. Only the API processor count was set. There was no equivalent four-CPU quota for the entire host.

Before the change the handler loaded two complete EF entities per row, including identity, audit properties and submission keys. It fetched active grants before paging and then queried the active user, active unit and scope separately per distinct unit after the read. The shared-page projection now excludes those private properties, and the second live authorization check batches active grants by permission. Both tenant predicates, active user checks, unit filtering before the cursor and the post-read revocation check remain. There is no shared result cache.

An exploratory five bursts of 20 on pre-change Windows binaries gave 100/100 validated pages in 40.001 s, p50 153.9 ms and p95 288.2 ms. A build overlapped it and encountered API file locks. That short diagnostic already met the latency threshold. The Linux outlier was not reproduced locally and cannot be attributed solely to the query. A first candidate attempt ended with its parent session and was excluded entirely. The complete run used a new database, uninterrupted timing and no parallel test suite.

### Reproduction

Use a disposable local deployment only, with PostgreSQL 18.7, Valkey 9.2.1, RustFS 1.0.7 and Mailpit 1.34.1. Apply DbMigrator and seed the synthetic demo. Create 20 distinct `studioqa1@example.invalid` through `studioqa20@example.invalid` users in the synthetic root tenant with only ReadStudio and direct grants in the test unit. Use a fixture-only password supplied privately. Insert one approved definition with five required text fields and 150 approved records in that unit. For record n use subject `Asset n` and values `Item n-1` through `Item n-5`. No historical corrections are present. Seeded load rows are outside the live approval scenarios.

From the repository root, with dashboard dependencies installed, supply `STUDIO_QA_ORIGIN` (HTTPS localhost and port), `STUDIO_QA_UNIT` and `STUDIO_QA_PASSWORD` to [the replay driver](../scripts/studio-register-load.mjs). Run `node scripts/studio-register-load.mjs`. The measured local driver used the same request pattern and assertions with a local start signal and separate logging. The portable version adds a localhost guard, no redirects and a nonzero exit on gate failure. Its syntax and missing-input refusal were checked separately.

Authenticate with 8.5 seconds between users and warm each context once. Dispatch 75 synchronized bursts of 20 GETs to `/api/v1/workflows/studio?register=true` every eight seconds. Time through JSON parsing, validation and response disposal. Every page must be HTTP 200 with 100 rows, all in the expected unit, approved, five fields each, redacted requester and matching first value. Nearest rank percentiles include only successful reads. Browser paint, writes, sign-in and warm-up are excluded.
