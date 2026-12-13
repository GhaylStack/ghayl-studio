# Ghayl Studio

[العربية](README.ar.md) · [GitHub](https://github.com/GhaylStack/ghayl-studio) · [Actions](https://github.com/GhaylStack/ghayl-studio/actions)

A unit can publish an approved bilingual form and validate incoming entries against the approved field definitions.

**Private development build** · Internal application builder · `/studio`

## Run locally

Use the prepared checkout with the generated solution and migration. Install .NET SDK 11.0.101, Node.js 26.14.0 and Docker with Linux containers.

- Windows · `.\run-local.cmd`
- Bash · `bash run-local.sh`
- Dashboard default · `http://localhost:5174/studio` · Check the assigned port in Aspire.

Use a requester with an active unit grant and a separate reviewer with `Permissions.Workflows.Approve` on an active approval path.

`Permissions.Workflows.Request` · `Permissions.Workflows.ManageDefinitions`

## First check

Design a text field and a date field, get independent approval and verify that an incomplete entry is rejected.

Design 1–12 text, date, choice or reference fields. Lists apply unit scope before a 100-row page. Dashboard search covers the loaded page. Layout restoration creates a new compatible release. No destructive rollback, arbitrary code, direct SQL, external connectors or general page designer.

## Handbook

[Introduction](docs/en/introduction.md) · [Quick start](docs/en/quickstart.md) · [User guide](docs/en/product.md) · [Architecture](docs/en/architecture.md) · [Development](docs/en/development.md) · [Testing](docs/en/testing.md) · [Deployment](docs/en/deployment.md) · [Known limitations](docs/en/known-limitations.md) · [Roadmap](docs/en/roadmap.md)

Build the local handbook with `npm install --ignore-scripts` then `npm run docs:build`. Open `site/index.html`.

[Competitor research](docs/research/competitors.md) · [Verification status](docs/TEST-EVIDENCE.md) · [GhaylStack 1.1.0](https://github.com/GhaylStack/ghaylstack/tree/8de49efb83121816f5842628946ce6a6096fc94b)

Keep the original LICENSE, NOTICE, third-party notices and font licenses with redistributed source.
