using Mediator;

namespace GhaylStudio.Modules.Workflows.Contracts.v1;

public sealed record StudioField(string English, string Arabic, string Kind, string? Value);
public sealed record CreateIntakeCommand(Guid VersionId, Guid SubmissionKey, string Subject,
    Guid? FormId, IReadOnlyList<StudioField> Fields) : ICommand<Guid>;
public sealed record IntakeDto(Guid Id, WorkflowRequestDto Request,
    Guid? FormId, IReadOnlyList<StudioField> Fields);
public sealed record ListIntakesQuery(Guid? RequestId, bool Published) : IQuery<IReadOnlyList<IntakeDto>>;
