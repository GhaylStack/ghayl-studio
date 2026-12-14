using Mediator;

namespace GhaylStudio.Modules.Workflows.Contracts.v1;

public sealed record StudioChoice(string Key, string English, string Arabic);
public sealed record StudioField(string English, string Arabic, string Kind, string? Value,
    string? Key = null, bool Required = true, IReadOnlyList<StudioChoice>? Choices = null,
    string? WhenField = null, string? WhenValue = null, Guid? RelatedCollection = null, bool HideFromRegister = false);
public sealed record CreateIntakeCommand(Guid VersionId, Guid SubmissionKey, string Subject,
    Guid? FormId, IReadOnlyList<StudioField> Fields, Guid? PreviousId = null, int? ExpectedRevision = null) : ICommand<Guid>;
public sealed record IntakeDto(Guid Id, WorkflowRequestDto Request,
    Guid? FormId, IReadOnlyList<StudioField> Fields, Guid? PreviousId, Guid CollectionId, int Edition, Guid? DraftKey);
public sealed record ListIntakesQuery(Guid? RequestId, bool Published, bool Register = false, Guid? Before = null, bool Baseline = false) : IQuery<IReadOnlyList<IntakeDto>>;
