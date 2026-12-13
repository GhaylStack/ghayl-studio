# Ghayl Studio · Windows verification

2026-12-13 · Windows, .NET SDK 11.0.101, Python 3.13.16, Docker Engine 29.10.1. Independent checkouts from the private implementation branch. Each result below applies only to its linked revision.

تخص النتائج الالتزام المحدد في كل قسم. لا تثبت هذه الفحوص نجاح GitHub Actions أو اكتمال متطلبات الإصدار.

## Commands

Run from a clean repository root with Python UTF-8 mode enabled. The HTTP step requires the source gate and a successful unit suite.

```powershell
$env:PYTHONUTF8=1
$env:DOTNET_PROCESSOR_COUNT=4
python scripts/validate-repository.py
python .github/scripts/check-product.py
dotnet test src/Tests/Workflows.Tests/Workflows.Tests.csproj -c Release --logger 'trx;LogFileName=unit.trx'
dotnet test src/Tests/Integration.Tests/Integration.Tests.csproj -c Release --filter 'FullyQualifiedName~WorkflowTests.Studio_' --blame-hang-timeout 8min --blame-hang-dump-type none --logger 'trx;LogFileName=http.trx'
```

## [0b19aefc26b4](https://github.com/GhaylStack/ghayl-studio/commit/0b19aefc26b4684ee0f6a2c6bed083db4caeb520)

Bilingual documentation, product metadata, XML and source provenance validated.
Verified GhaylStudio source, migration and test selection.

**unit** · 10/10 passed. Exit code 0.

- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Skip", revision: 1)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Approve", revision: 0)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "29/02/2024", valid: False)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Path_requires_an_ordered_step_with_a_supported_assignee`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2024-02-29", valid: True)`
- Passed · `Workflows.Tests.IntakeTests.Validate_required_identity_and_product_fields`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2025-02-29", valid: False)`
- Passed · `Workflows.Tests.IntakeTests.Reject_ambiguous_keys_hidden_values_unknown_options_and_forward_dependencies`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: null, valid: False)`

**http** · 4/4 passed. Exit code 0.

- Passed · `Integration.Tests.Tests.Workflows.WorkflowTests.Studio_draft_retries_are_atomic_and_foreign_tenants_cannot_access_the_record`
- Passed · `Integration.Tests.Tests.Workflows.WorkflowTests.Studio_publication_serializes_editions_and_scopes_register_reads`
- Passed · `Integration.Tests.Tests.Workflows.WorkflowTests.Studio_reviewer_can_read_and_approve_only_after_submission`
- Passed · `Integration.Tests.Tests.Workflows.WorkflowTests.Studio_filters_units_before_paging_past_101_newer_foreign_forms`

## [b62b5a35a503](https://github.com/GhaylStack/ghayl-studio/commit/b62b5a35a5031d7fc3f71a39e1d70131cfa1fc67)

Bilingual documentation, product metadata, XML and source provenance validated.
Verified GhaylStudio source, migration and test selection.

**unit** · 10/10 passed. Exit code 0.

- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2025-02-29", valid: False)`
- Passed · `Workflows.Tests.IntakeTests.Reject_ambiguous_keys_hidden_values_unknown_options_and_forward_dependencies`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Approve", revision: 0)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Skip", revision: 1)`
- Passed · `Workflows.Tests.IntakeTests.Validate_required_identity_and_product_fields`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "29/02/2024", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Path_requires_an_ordered_step_with_a_supported_assignee`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2024-02-29", valid: True)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "", valid: False)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: null, valid: False)`

http · failed before a TRX report was produced. CA1826, S6608

## [344320a1393f](https://github.com/GhaylStack/ghayl-studio/commit/344320a1393f236a0c2fa96fa36e19f5bd81689d)

Bilingual documentation, product metadata, XML and source provenance validated.
Verified GhaylStudio source, migration and test selection.

**unit** · 10/10 passed. Exit code 0.

- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2025-02-29", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Skip", revision: 1)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: null, valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Approve", revision: 0)`
- Passed · `Workflows.Tests.IntakeTests.Validate_required_identity_and_product_fields`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2024-02-29", valid: True)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Path_requires_an_ordered_step_with_a_supported_assignee`
- Passed · `Workflows.Tests.IntakeTests.Reject_ambiguous_keys_hidden_values_unknown_options_and_forward_dependencies`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "29/02/2024", valid: False)`

http · failed before a TRX report was produced. CA1707, S101

## [c6f37328adcd](https://github.com/GhaylStack/ghayl-studio/commit/c6f37328adcd5c0fb51bdac7fce04e3dda146e07)

Bilingual documentation, product metadata, XML and source provenance validated.
Missing ProductStudioRecords.

**unit** · 10/10 passed. Exit code 0.

- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: null, valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Path_requires_an_ordered_step_with_a_supported_assignee`
- Passed · `Workflows.Tests.IntakeTests.Validate_required_identity_and_product_fields`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Approve", revision: 0)`
- Passed · `Workflows.Tests.IntakeTests.Reject_ambiguous_keys_hidden_values_unknown_options_and_forward_dependencies`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2025-02-29", valid: False)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Skip", revision: 1)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "2024-02-29", valid: True)`
- Passed · `Workflows.Tests.IntakeTests.Enforce_calendar_dates(value: "29/02/2024", valid: False)`

http · no completed run recorded.

## [687882393698](https://github.com/GhaylStack/ghayl-studio/commit/687882393698dd6c1ba6be973860715f8c01ec71)

Bilingual documentation, product metadata, XML and source provenance validated.
Missing ProductStudioRecords.

unit · failed before a TRX report was produced. CA1307

http · no completed run recorded.

## [625789475349](https://github.com/GhaylStack/ghayl-studio/commit/6257894753490273a7a427992f4905d11c8f3117)

Bilingual documentation, product metadata, XML and source provenance validated.
Missing ProductStudioRecords.

**unit** · 4/4 passed. Exit code 0.

- Passed · `Workflows.Tests.WorkflowValidationTests.Path_requires_an_ordered_step_with_a_supported_assignee`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Skip", revision: 1)`
- Passed · `Workflows.Tests.WorkflowValidationTests.Invalid_action_or_revision_is_rejected(action: "Approve", revision: 0)`
- Passed · `Workflows.Tests.IntakeTests.Validate_required_identity_and_product_fields`

http · no completed run recorded.

## Remaining checks

Re-run on the integrated head. Complete architecture, both web builds, live bilingual browser journeys, backup and restore, load tests and release verification. See [release scope](FEATURE-MATRIX.md).

## Handbook and launcher preflight

[Implementation b62b5a35a503](https://github.com/GhaylStack/ghayl-studio/commit/b62b5a35a5031d7fc3f71a39e1d70131cfa1fc67) with the docs/.gitattributes LF rule from this review. Windows, Node 26.14.0, npm 11.21.3. The archive SHA-256 matched the Node distribution manifest.

CheckOnly detected the SDK, Node and Docker Linux engine. It warned about PATH length. It starts no services.

Generated 22 HTML pages. Checked 572 local references, Arabic RTL and English LTR markup, and coverage of both search indexes. No changed or untracked site files after regeneration. External links and browser interactions need separate checks.

Use a fresh checkout containing both branches so the line-ending rule applies.

```powershell
.\run-local.cmd -CheckOnly
npm ci --ignore-scripts --no-audit --no-fund
node scripts/build-docs.mjs
python -X utf8 scripts/check-handbook.py
git diff --exit-code -- site
git ls-files --others --exclude-standard -- site
```
