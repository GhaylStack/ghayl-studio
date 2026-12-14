using GhaylStudio.Framework.Core.Domain;

namespace GhaylStudio.Modules.Workflows.Domain;

public sealed class Intake : AggregateRoot<Guid>, IAuditableEntity
{
    public Intake() => Id = Guid.CreateVersion7();

    public string TenantId { get; internal set; } = default!;
    public Guid RequestId { get; internal set; }
    public Guid SubmissionKey { get; internal set; }
    public Guid RequesterId { get; internal set; }
    public Guid? FormId { get; internal set; }
    public Guid? PreviousId { get; internal set; }
    public Guid CollectionId { get; internal set; }
    public int Edition { get; internal set; }
    public string FieldsJson { get; internal set; } = default!;
    public DateTimeOffset CreatedOnUtc { get; internal set; }
    public string? CreatedBy { get; internal set; }
    public DateTimeOffset? LastModifiedOnUtc { get; internal set; }
    public string? LastModifiedBy { get; internal set; }
}
