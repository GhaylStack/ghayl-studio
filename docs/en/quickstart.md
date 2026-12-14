# Start Ghayl Studio

## Try the sample

[Open the interactive tour](https://ghaylstack.github.io/ghayl-studio/index.en.html#tour) without an account or install. For offline use, [download the source ZIP](https://github.com/GhaylStack/ghayl-studio/archive/refs/heads/codex/ghayl-experience.zip), extract it to a short path and open `site/index.en.html`. The demo runs in your browser with sample data.

## Start the application

This is a development source snapshot. To run the API, Admin and Dashboard, use an isolated environment with synthetic data. First startup downloads packages, creates persistent volumes and runs database migrations. Back up existing data and keys before upgrades.

## Prerequisites

.NET SDK 11.0.101 · Node.js 26.14.0 · Docker (Linux)

For Git, run the first two commands to clone the preview. For ZIP, open the extracted folder and start with `dotnet --version`.

```sh
git clone --branch codex/ghayl-experience https://github.com/GhaylStack/ghayl-studio.git
cd ghayl-studio
dotnet --version
node --version
docker info
```

Check for the generated solution `src/GhaylStudio.slnx` and the migration `ProductStudioRecords`. If either is missing, verify the selected release branch and the archive digest before continuing.

## Start one launcher

- Windows · `.\run-local.cmd -CheckOnly` → `.\run-local.cmd`
- Linux / macOS · `bash run-local.sh`

Open the Aspire dashboard URL printed in the terminal. Wait for DbMigrator to complete, then open the Dashboard and API links shown in Resources. Assigned ports take precedence over these defaults.

| Resource | Local example |
| --- | --- |
| Dashboard | `http://localhost:5174/studio` |
| Admin | `http://localhost:5173` |
| API (HTTPS) | `https://localhost:7030/api/v1/workflows/studio` |
| API (HTTP) | `http://localhost:5030/api/v1/workflows/studio` |

## Check access

Use a requester with an active unit grant and a separate reviewer with `Permissions.Workflows.Approve` on an active approval path.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

Open the authenticated dashboard. A direct API browser visit can return 401 without an access token. For 403, review grants in the active tenant. If the schema is missing, check DbMigrator logs. Stop the launcher with Ctrl+C.

[User guide](product.md)

## Try approved form transfer

Choose a published version. Verify the package signature and origin at the destination before import. Review the grants for each connector. The application validates the signature before opening a draft. The package excludes connection settings. Review connectors separately at the destination.

Open the tour on the product home page to compare views and try the local exercise without sending data. Saving in the application requires a signed-in account with the appropriate access.

For a Linux source launch, check `docker info` and `docker buildx version`. Service images require BuildKit. For the optional Compose path only, if Compose 2.40.3 asks for `FSH_API_URL` despite a configured `GHAYL_API_URL`, duplicate the four `GHAYL_` URL values under the matching `FSH_` names for `API_URL`, `ADMIN_URL`, `DASHBOARD_URL` and `S3_PUBLIC_URL` in the local environment file. Keep passwords and keys outside source control.
