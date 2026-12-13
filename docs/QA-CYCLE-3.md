# Studio QA cycle 3 · 2026-12-13

## Register workload

The baseline in [cycle 2](QA-CYCLE-2.md) missed the proposed 500 ms p95 target at 2,727 ms on Linux with four CPUs and concurrent browser work. This cycle used an existing Windows workstation, a Release API in Development with `DOTNET_PROCESSOR_COUNT=4`, a local development certificate and separate disposable Docker services. Only the API processor count was set. There was no equivalent four-CPU quota for the entire host.

Before the change the handler loaded two complete EF entities per row, including identity, audit properties and submission keys. It fetched active grants before paging and then queried the active user, active unit and scope separately per distinct unit after the read. The shared-page projection now excludes those private properties, and the second live authorization check batches active grants by permission. Both tenant predicates, active user checks, unit filtering before the cursor and the post-read revocation check remain. There is no shared result cache.

An exploratory five bursts of 20 on pre-change Windows binaries gave 100/100 validated pages in 40.001 s, p50 153.9 ms and p95 288.2 ms. A build overlapped it and encountered API file locks. That short diagnostic already met the latency threshold. The Linux outlier was not reproduced locally and cannot be attributed solely to the query. A first candidate attempt ended with its parent session and was excluded entirely. The complete run used a new database, uninterrupted timing and no parallel test suite.

### Reproduction

Use a disposable local deployment only, with PostgreSQL 18.7, Valkey 9.2.1, RustFS 1.0.7 and Mailpit 1.34.1. Apply DbMigrator and seed the synthetic demo. Create 20 distinct `studioqa1@example.invalid` through `studioqa20@example.invalid` users in the synthetic root tenant with only ReadStudio and direct grants in the test unit. Use a fixture-only password supplied privately. Insert one approved definition with five required text fields and 150 approved records in that unit. For record n use subject `Asset n` and values `Item n-1` through `Item n-5`. No historical corrections are present. Seeded load rows are outside the live approval scenarios.

From the repository root, with dashboard dependencies installed, supply `STUDIO_QA_ORIGIN` (HTTPS localhost and port), `STUDIO_QA_UNIT` and `STUDIO_QA_PASSWORD` to [the replay driver](../scripts/studio-register-load.mjs). Run `node scripts/studio-register-load.mjs`. The measured local driver used the same request pattern and assertions with a local start signal and separate logging. The portable version adds a localhost guard, no redirects and a nonzero exit on gate failure. Its syntax and missing-input refusal were checked separately.

Authenticate with 8.5 seconds between users and warm each context once. Dispatch 75 synchronized bursts of 20 GETs to `/api/v1/workflows/studio?register=true` every eight seconds. Time through JSON parsing, validation and response disposal. Every page must be HTTP 200 with 100 rows, all in the expected unit, approved, five fields each, redacted requester and matching first value. Nearest rank percentiles include only successful reads. Browser paint, writes, sign-in and warm-up are excluded.

### Result

**Passed locally on 5d7296c41afe156f2390cbc4219a3dbd48cca145.** From 13:46:55.170 to 13:56:55.177 UTC, 600.009 seconds by monotonic clock. All 1,500 measured pages passed, 150,000 rows validated and zero errors. Throughput 2.50 requests/s. p50 99.11 ms, p95 140.06 ms, p99 169.50 ms and max 209.71 ms. The [rounded raw measurements](qa-register-times.csv) have 75 synchronized bursts with one duration per reader. Recomputing the four nearest-rank values from these 1,500 timings reproduced the rounded summary. The result covers this Windows fixture only. Repeat the workload under the original Linux resource limits before drawing any cross-platform conclusions.

## Backend and browser environment

Existing Windows 11 workstation, SDK 11.0.101, Node 26.13.1 and Playwright 1.65.2. Production application sources remained unchanged across 5d7296c, 1e0d858 and aff38ef. The latter two added test, tooling and documentation changes. The interrupted baseline build hit locked DLLs, then an initial integration build needed a missing test namespace and a replacement for Last() flagged by analyzers. The following Release builds passed with zero warnings and errors.

```powershell
dotnet build src/GhaylStudio.slnx --no-restore -c Release -warnaserror -m:2
dotnet build src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --no-restore --no-dependencies -warnaserror -m:2
dotnet test src/Tests/Workflows.Tests/Workflows.Tests.csproj --no-build -c Release
dotnet test src/Tests/Architecture.Tests/Architecture.Tests.csproj --no-build -c Release
dotnet test src/Tests/Integration.Tests/Integration.Tests.csproj --no-build -c Release --filter FullyQualifiedName~WorkflowTests.Studio_
```

The initial 5d7296c Studio HTTP selection passed 7/7. It covers active-route pinning at creation, submission and approval, duplicate and altered retries, independent review, competing revisions, compatibility and visibility. The earlier field layout was republished after a correction and the code, date and new choice remained intact. The reader could not retrieve a protected value in the register or use a request ID to open the workflow. A visible field conditional on a protected choice was rejected.

At 1e0d858bbfd29bdc5ce085c3588e4303028f9639 the selection grew to **8/8**. The additional test accepted an owned approved location and rejected a different operator’s reference, a schema ID, an entry in another collection and a route in another unit. Workflows passed **11/11**, Architecture **64/64**. No skips.

## Live browser matrix

A separate disposable Acme unit had four distinct identities. Each held only its role and matching direct grants, respectively Request + ManageDefinitions, Approve, Request, and ReadStudio. The active one-step path assigned the reviewer with self-approval prevention. The fixture supplied the path, unit and accounts through SQL. Forms, rows and decisions were created through real dashboard requests. Initial use of the root fixture for dashboard login was correctly denied with 403. The driver switched to tenant users. No authentication policy was changed.

A temporary Playwright driver launched four Chromium contexts with reduced motion and Vite on port 16715 against the Release HTTPS API on port 16714. The development certificate was accepted only inside the test clients. No route interception.

| Locale and direction | 360 light | 360 dark | 768 light | 768 dark | 1440 light | 1440 dark |
| --- | --- | --- | --- | --- | --- | --- |
| en-US LTR | Pass | Pass | Pass | Pass | Pass | Pass |
| ar-OM RTL | Pass | Pass | Pass | Pass | Pass | Pass |

13:58:20–14:02:24 UTC. Each combination exercised these steps.

1. Type long Arabic and English equipment labels. Add a mixed-direction sample `00017-أ` with Tab and Enter. Switch role and preview language. Observe zero workflow mutations before draft save. The sample never created a request or decision in the restored dataset. This checks the absence of a workflow trigger, not external delivery queues.
2. Name and save a new form. Submit from the detail screen. Open the detail in a separate reviewer context and approve.
3. As operator choose the published form, enter `00017`, save and submit. Approve as reviewer. As reader search for an absent term and then the code. Verify the literal value. Across the 12 journeys all 24 saves, 24 submissions and 24 approvals returned HTTP 200.
4. Check root direction, theme and page width. The path-to-save Tab transition required the visible focus state. The driver used keyboard activation, Unicode insertion, locator focus and direct navigation to detail screens. Login used field filling and a click. This did not test unaided Tab traversal through the entire application.

After restarting the API and reopening all four sessions, the reader found the last code. Its owner edited the approved entry to `00018`, submitted and obtained independent approval. The reader found the replacement. The builder used the source as a template twice and published both. The three collection/form IDs and the three field IDs were distinct. Each copy had zero data cells. The database contained exactly 27 Acme requests, 27 intake records and 108 audit decisions for 24 initial approvals, one correction and two templates.

Axe-core 4.14.1 ran the color-contrast rule on main at 360 px for the live designer and reader. English produced 23 and 8 passing nodes per theme, Arabic 12 and 3. Across eight checks there were zero violations or incomplete nodes. This is a sampled automated contrast check. Manual assistive technology and focus review remain open.

### Auxiliary requests

At 14:03:07.425 UTC Chromium logged `net::ERR_ABORTED` for tenant status when navigating away. At 14:03:08 the API logged an Npgsql transport cancellation and a 500 for that route. SSE streams were aborted at 14:03:34.888 and .889 before a disposed-object exception in the SSE path at 14:03:37. Timing is consistent with navigation cancellation. The logs do not prove the precise source of the disposed object. No Studio request failed. After the database recovery exercise, four Acme roles each performed five consecutive tenant-status reads, SSE token requests, stream openings and deliberate closes. All 20 status and 20 token calls returned 200 and all 20 streams opened. No matching errors appeared during this follow-up. Retain cancellation handling as an operational observation.

### Dashboard regression

On aff38ef71c997ac4922ecd691b89651f266d8175, scoped ESLint exited 0. The first mocked run collided with the live Vite lock. After stopping the live server the isolated mocked run passed **19/19** with one Chromium worker. This included register/preview parity, literal markup, scoped search, reduced motion, loading, failure, retry and empty states. Mocked shell SignalR negotiation warnings are outside the live SSE results. The npm wrapper failed to resolve tsc on the long Windows path. The same build steps succeeded directly with a shortened process PATH.

```powershell
Set-Location clients/dashboard
node node_modules/typescript/bin/tsc -b
node node_modules/vite/bin/vite.js build
node node_modules/eslint/bin/eslint.js src/pages/studio tests/workflows/studio.spec.ts
node node_modules/@playwright/test/cli.js test tests/workflows/studio.spec.ts --workers=1 --project=chromium --reporter=list
```

The temporary Playwright configuration overrode only the Vite launch command, port (15681), test root and output directory.

## Recovery

The disposable database was dumped in memory with `pg_dump -Fc` and restored with `pg_restore --exit-on-error` to a separate PostgreSQL 18.7 container with networking disabled. Ordered row JSON digests and counts matched by tenant for Intakes, Requests and Decisions, including actor and timestamps. Root had 151 fixture rows and 151 requests. Acme had the 27 live rows and 108 decisions described above. The test then denied database connections and terminated sessions in the disposable source. Readiness returned 503. Re-enabling connections restored 200. Identity and realtime requests showed database failures during the deliberate interruption. Both disposable service groups and the restore container were removed. No physical off-host, attachment recovery or clean-machine installation is inferred.

## Build provenance

The load and live services used binaries built with the local product edits subsequently committed as 5d7296c. The API informational version still carried the prior checkout 40ca49b5027aa6341355fc7f7ed833dd89b9e75e because the first compilation preceded the source commit. This was a working-tree measurement. It was not rerun against an immutable release package. The production source comparison `git diff --exit-code 5d7296c aff38ef -- src/Modules src/Host clients/dashboard/src` was clean. The CLI and SDK rebuild used the committed application revision aff38ef71c997ac4922ecd691b89651f266d8175 with only evidence documents pending.

`dotnet build src/GhaylStudio.slnx -c Release --no-restore -m:2 -warnaserror -p:SourceRevisionId=aff38ef71c997ac4922ecd691b89651f266d8175` succeeded in 3m32s with zero warnings and errors. Both files under the Release API output reported ProductVersion `1.1.0+aff38ef71c997ac4922ecd691b89651f266d8175`. Workflows 11/11 and Architecture 64/64 passed again on the rebuilt assemblies. The 8 HTTP cases above preceded this metadata rebuild.

| Local rebuilt file | SHA-256 |
| --- | --- |
| GhaylStudio.Api.dll | 099A1F7E51EDF4066576B59201F961942F0C1BF46FAA76112CF5D31B77296E7F |
| GhaylStudio.Modules.Workflows.dll | 7F39A240AD35DE23183A408A69BDBA50E32A0513C8F0238ADC7015FE0AE905C7 |
