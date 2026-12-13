# Testing

Run these checks against a single commit with Docker available for the integration fixture.

## Focused checks

```sh
dotnet build src/GhaylStudio.slnx -c Release -warnaserror
dotnet test src/Tests/Workflows.Tests/Workflows.Tests.csproj -c Release
dotnet test src/Tests/Architecture.Tests/Architecture.Tests.csproj -c Release
dotnet test src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --filter "FullyQualifiedName~WorkflowTests.Studio_"
npm ci --prefix clients/dashboard
npm run build --prefix clients/dashboard
npm run lint --prefix clients/dashboard
cd clients/dashboard
npx --no-install playwright install chromium
npm run test:e2e -- --project=chromium tests/workflows/studio.spec.ts
```

The final two commands run inside the dashboard directory. The Playwright suite intercepts HTTP calls. To test real persistence, run the integration suite and repeat the workflow in [the local application](quickstart.md).

## Manual acceptance

1. Design a text field and a date field, get independent approval and verify that an incomplete entry is rejected.
2. Sign in as another tenant. Confirm the first record cannot be read. Repeat the write without the required grant and check for denial.
3. Reload after server restart. Check Arabic RTL and English, light and dark themes, narrow screens and keyboard focus.

For evidence record the commit, run URL, test output and any skipped checks. This guide specifies commands and expected behavior. Verify outcomes in [GitHub Actions](https://github.com/GhaylStack/ghayl-studio/actions).

## Keyboard and screen-reader check for local preview

Use a test tenant, synthetic data and a designer with request and definition-management permissions. Record the browser, screen reader, versions, language, theme and viewport. Repeat in Arabic and English.

1. Open Studio. Confirm the preview region has a name and the first blank text field is announced as Field 1. Give it Arabic and English labels, enter a draft subject and choose an approval path.
2. Type 00016 in the preview field and press Enter. Verify the row appears locally, focus stays in the field and the updated row count is announced. Type 00017, Tab to Add sample row and press Enter. Expect two rows. Neither action should send a workflow POST or change the page.
3. Switch to Reader and switch the preview language. Verify the announced role and language, the named table, the new column language and the absence of editing controls. Confirm that no field marked hidden from the register is read aloud.
4. Leave without saving. Record the actual announcements and any unexpected focus movement. Browser assertions alone do not verify speech output.
