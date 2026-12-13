using System.Text.Json;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Domain;
using Microsoft.EntityFrameworkCore;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

// Caller holds the same tenant transaction lock as decisions and organization grant changes.
internal static class StudioPublication
{
    internal static StudioField[] Fields(Intake row) => Fields(row.FieldsJson);
    internal static StudioField[] Fields(string json) => JsonSerializer.Deserialize<StudioField[]>(json)!;

    // Shared registers expose approved values only. Keep the complete schema for operators,
    // owners and authorized reviewers on their existing, separately authorized routes.
    internal static StudioField[] RegisterFields(string json)
    {
        var fields = Fields(json);
        return Array.Exists(fields, f => f.HideFromRegister)
            ? Array.FindAll(fields, f => !f.HideFromRegister)
            : fields;
    }

    internal static bool Compatible(IReadOnlyList<StudioField> before, IReadOnlyList<StudioField> after)
    {
        var remaining = after.ToDictionary(f => f.Key ?? f.English, StringComparer.Ordinal);
        foreach (var old in before)
        {
            if (!remaining.Remove(old.Key ?? old.English, out var next) || next.Kind != old.Kind ||
                next.HideFromRegister != old.HideFromRegister ||
                next.RelatedCollection != old.RelatedCollection || next.WhenField != old.WhenField ||
                next.WhenValue != old.WhenValue || (!old.Required && next.Required) ||
                old.Choices?.Any(c => !next.Choices!.Any(n => n.Key == c.Key)) == true) return false;
        }
        return remaining.Values.All(f => !f.Required);
    }

    internal static async Task ValidateAsync(WorkflowWriter writer, Intake row, WorkflowDefinition path, CancellationToken ct)
    {
        if (!path.Active) throw WorkflowWriter.Conflict();
        var unit = path.UnitId;
        var db = writer.Db;
        string tenant = writer.Access.Tenant;
        var approved = from i in db.Intakes.AsNoTracking()
                       join r in db.Requests.AsNoTracking() on i.RequestId equals r.Id
                       where i.TenantId == tenant && r.TenantId == tenant && r.UnitId == unit && r.Status == "Approved"
                       select i;
        if (!await writer.Access.HasAsync(row.RequesterId, unit, P.Request, ct).ConfigureAwait(false) ||
            (row.FormId == null && !await writer.Access.HasAsync(row.RequesterId, unit, P.ManageDefinitions, ct).ConfigureAwait(false)))
            throw new Framework.Core.Exceptions.ForbiddenException();

        var fields = Fields(row);
        if (row.FormId is Guid form)
        {
            var schema = await approved.SingleOrDefaultAsync(i => i.Id == form && i.FormId == null, ct)
                .ConfigureAwait(false) ?? throw WorkflowWriter.Missing();
            if (!await db.Requests.AnyAsync(r => r.TenantId == tenant && r.Id == schema.RequestId &&
                    r.VersionId == path.Id, ct).ConfigureAwait(false) ||
                await approved.AnyAsync(i => i.PreviousId == form, ct).ConfigureAwait(false) ||
                JsonSerializer.Serialize(Fields(schema)) != JsonSerializer.Serialize(fields.Select(f => f with { Value = null })))
                throw WorkflowWriter.Conflict();
            row.CollectionId = schema.CollectionId;
            row.Edition = schema.Edition;
        }
        if (row.PreviousId is Guid previous)
        {
            var parent = await approved.SingleOrDefaultAsync(i => i.Id == previous, ct).ConfigureAwait(false)
                ?? throw WorkflowWriter.Missing();
            if (row.FormId == null)
            {
                if (parent.FormId != null || !Compatible(Fields(parent), fields)) throw WorkflowWriter.Conflict();
                row.CollectionId = parent.CollectionId;
                row.Edition = parent.Edition + 1;
            }
            else if (parent.FormId == null || parent.RequesterId != row.RequesterId || parent.CollectionId != row.CollectionId)
                throw WorkflowWriter.Missing();
            if (await approved.AnyAsync(i => i.PreviousId == previous, ct).ConfigureAwait(false))
                throw WorkflowWriter.Conflict();
        }
        foreach (var field in fields.Where(f => f.RelatedCollection.HasValue))
        {
            var related = approved.Where(i => i.CollectionId == field.RelatedCollection);
            if (!await related.AnyAsync(i => i.FormId == null, ct).ConfigureAwait(false)) throw WorkflowWriter.Missing();
            if (field.Value is null) continue;
            Guid target = Guid.Parse(field.Value);
            if (!await related.AnyAsync(i => i.Id == target && i.FormId != null && i.RequesterId == row.RequesterId, ct)
                .ConfigureAwait(false)) throw WorkflowWriter.Missing();
        }
    }
}
