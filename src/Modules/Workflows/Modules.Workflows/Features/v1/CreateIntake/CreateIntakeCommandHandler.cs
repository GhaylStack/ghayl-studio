using System.Text.Json;
using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Domain;
using Mediator;
using Microsoft.EntityFrameworkCore;
using P = GhaylStudio.Modules.Workflows.Contracts.WorkflowPermissions;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed class CreateIntakeCommandHandler(WorkflowWriter writer) : ICommandHandler<CreateIntakeCommand, Guid>
{
    public ValueTask<Guid> Handle(CreateIntakeCommand command, CancellationToken cancellationToken)
        => CreateAsync(command, null, cancellationToken);

    internal ValueTask<Guid> CreateAsync(CreateIntakeCommand command, string? provenance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var ct = cancellationToken;
        return writer.WriteAsync(async () =>
        {
            var db = writer.Db;
            string tenant = writer.Access.Tenant;
            var actor = writer.Access.Actor;
            var path = await db.Definitions.SingleOrDefaultAsync(d => d.TenantId == tenant &&
                d.Id == command.VersionId, ct).ConfigureAwait(false) ?? throw WorkflowWriter.Missing();
            await writer.Access.RequireAsync(path.UnitId, P.Request, ct).ConfigureAwait(false);
            var previous = await db.Intakes.SingleOrDefaultAsync(x => x.TenantId == tenant &&
                x.RequesterId == actor && x.SubmissionKey == command.SubmissionKey, ct).ConfigureAwait(false);
            if (previous is not null)
            {
                var existing = await db.Requests.SingleAsync(r => r.TenantId == tenant &&
                    r.Id == previous.RequestId, ct).ConfigureAwait(false);
                if (existing.VersionId != path.Id || existing.RequesterId != actor ||
                    previous.FormId != command.FormId || previous.PreviousId != command.PreviousId)
                    throw WorkflowWriter.Conflict();
                if (provenance != null && !await db.Decisions.AnyAsync(d => d.TenantId == tenant &&
                    d.RequestId == existing.Id && d.Revision == 1 && d.Comment == provenance, ct).ConfigureAwait(false))
                    throw WorkflowWriter.Conflict();
                var updated = JsonSerializer.Serialize(command.Fields);
                if (existing.Subject == command.Subject.Trim() && JsonSerializer.Serialize(StudioPublication.Fields(previous)) == updated)
                    return existing.Id;
                if (command.ExpectedRevision != existing.Revision || existing.Status != "Draft" || !path.Active)
                    throw WorkflowWriter.Conflict();
                previous.FieldsJson = updated;
                await StudioPublication.ValidateAsync(writer, previous, path, ct).ConfigureAwait(false);
                existing.Subject = command.Subject.Trim();
                writer.Record(existing, "Edit", "Draft");
                return existing.Id;
            }
            if (!path.Active || command.ExpectedRevision.HasValue) throw WorkflowWriter.Conflict();
            if (command.FormId is null && !path.PreventSelfApproval) throw WorkflowWriter.Conflict();
            var request = new WorkflowRequest
            {
                TenantId = tenant, UnitId = path.UnitId, RequesterId = actor, VersionId = path.Id,
                Subject = command.Subject.Trim(), SourceType = "GhaylStudio"
            };
            var record = new Intake
            {
                TenantId = tenant, RequestId = request.Id, RequesterId = actor, SubmissionKey = command.SubmissionKey,
                FormId = command.FormId, PreviousId = command.PreviousId,
                FieldsJson = JsonSerializer.Serialize(command.Fields)
            };
            record.CollectionId = record.Id;
            record.Edition = 1;
            await StudioPublication.ValidateAsync(writer, record, path, ct).ConfigureAwait(false);
            request.SourceId = record.Id.ToString();
            db.Requests.Add(request);
            db.Intakes.Add(record);
            writer.Record(request, "Create", "Draft", provenance);
            return request.Id;
        }, cancellationToken);
    }
}
