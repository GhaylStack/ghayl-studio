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
            var previous = await db.Intakes.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenant &&
                x.RequesterId == actor && x.SubmissionKey == command.SubmissionKey, ct).ConfigureAwait(false);
            if (previous is not null)
            {
                var existing = await db.Requests.AsNoTracking().SingleAsync(r => r.TenantId == tenant &&
                    r.Id == previous.RequestId, ct).ConfigureAwait(false);
                if (existing.VersionId != path.Id || existing.RequesterId != actor || existing.Subject != command.Subject.Trim() ||
                    previous.FormId != command.FormId ||
                    !JsonSerializer.Deserialize<StudioField[]>(previous.FieldsJson)!.SequenceEqual(command.Fields))
                    throw WorkflowWriter.Conflict();
                return existing.Id;
            }
            if (!path.Active) throw WorkflowWriter.Conflict();
            if (command.FormId is Guid form)
            {
                var json = await (from intake in db.Intakes.AsNoTracking()
                    join source in db.Requests.AsNoTracking() on intake.RequestId equals source.Id
                    where intake.Id == form && intake.TenantId == tenant && source.TenantId == tenant &&
                        intake.FormId == null && source.Status == "Approved" && source.UnitId == path.UnitId
                    select intake.FieldsJson).SingleOrDefaultAsync(ct).ConfigureAwait(false) ?? throw WorkflowWriter.Missing();
                var schema = JsonSerializer.Deserialize<StudioField[]>(json)!;
                if (!schema.SequenceEqual(command.Fields.Select(f => f with { Value = null })))
                    throw WorkflowWriter.Conflict();
            }
            else
            {
                await writer.Access.RequireAsync(path.UnitId, P.ManageDefinitions, ct).ConfigureAwait(false);
                if (!path.PreventSelfApproval) throw WorkflowWriter.Conflict();
            }
            var request = new WorkflowRequest
            {
                TenantId = tenant, UnitId = path.UnitId, RequesterId = actor, VersionId = path.Id,
                Subject = command.Subject.Trim(), SourceType = "GhaylStudio"
            };
            var record = new Intake
            {
                TenantId = tenant, RequestId = request.Id, RequesterId = actor, SubmissionKey = command.SubmissionKey,
                FormId = command.FormId,
                FieldsJson = JsonSerializer.Serialize(command.Fields)
            };
            request.SourceId = record.Id.ToString();
            db.Requests.Add(request);
            db.Intakes.Add(record);
            writer.Record(request, "Create", "Draft");
            return request.Id;
        }, cancellationToken);
    }
}
