using GhaylStudio.Modules.Workflows.Contracts.v1;
using GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;
using Shouldly;
using Xunit;

namespace Workflows.Tests;

public sealed class IntakeTests
{
    [Fact]
    public void Validate_required_identity_and_product_fields()
    {
        var validator = new CreateIntakeCommandValidator();
        var command = new CreateIntakeCommand(Guid.NewGuid(), Guid.NewGuid(), "Synthetic", null, [new StudioField("Asset", "الأصل", "text", null)]);
        validator.Validate(command).IsValid.ShouldBeTrue();
        validator.Validate(command with { VersionId = Guid.Empty }).IsValid.ShouldBeFalse();
        validator.Validate(command with { Subject = " " }).IsValid.ShouldBeFalse();
        validator.Validate(command with { SubmissionKey = Guid.Empty }).IsValid.ShouldBeFalse();
        validator.Validate(command with { Fields = [] }).IsValid.ShouldBeFalse();
    }
}
