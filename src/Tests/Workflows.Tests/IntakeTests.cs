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
        validator.Validate(command with { Subject = "test\0invalid" }).IsValid.ShouldBeFalse();
        validator.Validate(command with { SubmissionKey = Guid.Empty }).IsValid.ShouldBeFalse();
        validator.Validate(command with { Fields = [] }).IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("2024-02-29", true)]
    [InlineData("2025-02-29", false)]
    [InlineData("29/02/2024", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Enforce_calendar_dates(string? value, bool valid)
    {
        var command = new CreateIntakeCommand(Guid.NewGuid(), Guid.NewGuid(), "Date", Guid.NewGuid(),
            [new StudioField("Date", "التاريخ", "date", value)]);
        new CreateIntakeCommandValidator().Validate(command).IsValid.ShouldBe(valid);
    }

    [Fact]
    public void Reject_ambiguous_keys_hidden_values_unknown_options_and_forward_dependencies()
    {
        var select = new StudioField("State", "الحالة", "choice", "ok", "state", true,
            [new("ok", "Ready", "جاهز"), new("bad", "Broken", "تالف")]);
        var note = new StudioField("Note", "ملاحظة", "text", null, "note", true, null, "state", "bad");
        var validator = new CreateIntakeCommandValidator();
        bool Valid(params StudioField[] fields) => validator.Validate(
            new CreateIntakeCommand(Guid.NewGuid(), Guid.NewGuid(), "Demo", Guid.NewGuid(), fields)).IsValid;
        Valid(select, note).ShouldBeTrue();
        Valid(select, note with { Value = "hidden" }).ShouldBeFalse();
        Valid(select with { Value = "bad" }, note).ShouldBeFalse();
        Valid(select with { Value = "bad" }, note with { Required = false }).ShouldBeTrue();
        Valid(select with { Value = "other" }).ShouldBeFalse();
        Valid(select with { Choices = [select.Choices![0], select.Choices[0]] }).ShouldBeFalse();
        Valid(select, note with { Key = "state" }).ShouldBeFalse();
        Valid(note, select).ShouldBeFalse();
        Valid(select with { Kind = "script" }).ShouldBeFalse();
    }
}
