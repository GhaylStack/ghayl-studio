# Ghayl Studio | Equipment register

Open `/studio` in the organization dashboard. Use a disposable unit and synthetic data. Studio generates one form and a table per collection.

## Assign access

Grant the role permission and the matching active unit scope in Organizations. The table below uses the prefix `Permissions.Workflows.`.

| Role | Permission | Result |
| --- | --- | --- |
| Builder | Request + ManageDefinitions | Create and revise a form on a path preventing self-approval |
| Reviewer | Approve | Decide an assigned pending step in the workflow inbox |
| Operator | Request | Submit a record and correct an approved personal record |
| Reader | ReadStudio | Search approved records for authorized units |

A user with both reader and operator grants can do both. The unit administrator should check inherited grants, delegated decisions, end dates and tenant-wide access. Approval makes the subject and field labels visible to people with access. Keep personal information out of labels.

## Build, test and release

1. Choose **Design a form**. Add a text code, a date and a condition choice. Enter unique English and Arabic labels. Use **Move up** to reorder. Add an optional note shown only for the damaged condition. A condition may refer only to an earlier choice.
2. Enter `00017` in preview, add a sample and switch languages. Reader preview shows the table. Operator preview also shows inputs. Samples stay in memory, up to ten rows. Reference previews use a sample code. Preview does not simulate a particular account’s grants.
3. Name the form, select an active approval path and save. Edit a draft from your recent records. Submit in the workflow detail view. A separate eligible reviewer compares a revision with its approved parent and decides. The previous release remains usable until final approval.
4. Select the approved form and its original active path. If the path was retired, the builder must publish a new form revision on an active path. Save and submit a record. A reference accepts an approved personal entry from the linked collection in that unit. A reader can now select the form and search approved rows. A correction creates another request. The old row stays visible until the correction is approved.
5. To rename or reorder, choose **New revision**. Keep stable field and option keys. Only optional fields may be added to existing releases. To restore an earlier presentation, copy that layout and submit it as a new revision. Removing data, changing types or conditions, removing choices and making optional fields mandatory are blocked. **Use as template** starts a separate collection with new field IDs and no records.

## Register visibility

Select **Hide value from shared register** on an internal field before first publication. This omits the field from approved row responses, register search and the reader preview. Operators still see input labels and authorized owners and reviewers can read the original workflow. Never put sensitive values in subjects, labels or choices. Hide dependent fields as well. A published visibility rule is fixed for that field. To publish a different policy, start a new collection.

## API and conflicts

POST `/api/v1/workflows/studio` accepts `versionId` (workflow), `submissionKey`, `subject`, `formId` (null for a definition), `fields` and optional `previousId` (approved parent). Use the same draft key and `expectedRevision` to edit. A matching retry returns the workflow UUID. On 409 refresh the draft or current publication and reconcile changes before retrying. Use a new key for a new intent. Decisions record actor, UTC time and revision.

Send the published fields in order with only their values changed. Text is limited to 300 characters. Use ISO dates, stable choice keys and UUID references. Omitted optional values and hidden values must be null. A choice has 2–20 options. The server compares the entire definition, validates the unit, and checks the current parent again under the workflow transaction lock at final approval.

GET the same route for personal rows, `?published=true` for approved schemas or `?register=true` for current approved rows. Use `before` with the last workflow request UUID for the next page of up to 100 authorized rows. The filter on personal records searches the loaded page. The shared register uses a separate search endpoint. `?requestId=<UUID>` requires workflow access. Add `&baseline=true` to compare a schema revision with its parent. The draft key is returned only to the draft owner.

[Operational limits](known-limitations.md) · [Migration and recovery](deployment.md) · [Research](../research/competitors.md)

## Move an approved form

A builder with Request and ManageDefinitions in the unit selects an approved standalone form. Open **Signed bundles and data sources** and choose **Download signed release**. Protect the JSON as internal material. Base64 encoding and the signature provide no confidentiality. The file contains the schema, labels, choices, environment, tenant, source unit, collection, release ID and edition. It excludes entries, workflow assignments, connection settings and keys. References to other collections cannot be promoted.

On the destination, use **Design a form** and select an active local path that prevents self-approval. Save other edits first. Choose the file and **Verify and open draft**. Studio verifies the signature and pinned origin before creating a separate collection. Review the source details and SHA-256 in the first history entry. The local draft is editable, so check the subsequent edit history too. Submit for independent approval. No local release is overwritten. For an interrupted transfer, retry the same file as the same actor on the same path. Unchanged retries return the same request. Reconcile a conflict with an edited draft instead of retrying blindly.

## Populate a choice field

In a new design, select a local path, list approved sources, select an alias and load choices. Inspect the codes and both translations. **Add as choice field** copies the options into a new field. Give it bilingual labels and review the complete design before saving. Only copy public options that can appear in approved schemas and exports. The current design stays on paths in the source unit until you remove all copied choice fields. The table is a snapshot. A later source change will not alter a saved release. See [operator setup](deployment.md).

## Search this table

Choose the approved form for your unit. Enter up to 200 characters. The server checks read access and searches before dividing results into pages of 25. Hidden values cannot produce matches. Recorded field and option labels appear under current headings.

1. In **Search in**, leave **Entire register** selected to match a record ID, subject, recorded field label, value or selected option label. A search for “Ready” can also find a record whose subject contains that word.
2. Choose the **Condition** column and search for “Ready” or “جاهز”. The search now checks only that column’s value and its selected option’s recorded labels in either language. A renamed field keeps its original key. An older entry may still show the earlier wording.
3. Change the column to return to page one. Clearing the text keeps the selected column and includes rows where that column exists, even if blank. Choose **Entire register** as well to include older rows created before the column was added.

For an API client, POST `/api/v1/workflows/studio/register/search` with `unitId`, `collectionId`, `search`, a one-based `page` and optional `fieldKey`. Copy the exact key from the approved field, or its English label for a legacy field without a key. Omit the key for the whole register. Keys must contain 1–64 characters. Unknown and hidden keys return zero matches. The filter narrows rows, while each match still returns all its public columns.
