using FluentValidation;
using GhaylStudio.Modules.Workflows.Contracts.v1;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed class CreateIntakeCommandValidator : AbstractValidator<CreateIntakeCommand>
{
    public CreateIntakeCommandValidator()
    {
        RuleFor(x => x.VersionId).NotEmpty();
        RuleFor(x => x.SubmissionKey).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(240);
        RuleFor(x => x.FormId).NotEqual(Guid.Empty);
        RuleFor(x => x).Must(ValidFields);
    }

    private static bool ValidFields(CreateIntakeCommand input)
    {
        if (input.Fields is not { Count: >= 1 and <= 12 }) return false;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var arabic = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in input.Fields)
        {
            if (field is null || string.IsNullOrWhiteSpace(field.English) || field.English.Length > 60 ||
                string.IsNullOrWhiteSpace(field.Arabic) || field.Arabic.Length > 60 ||
                !names.Add(field.English.Trim()) || !arabic.Add(field.Arabic.Trim()) ||
                field.Kind is not ("text" or "date")) return false;
            if (input.FormId is null)
            {
                if (field.Value != null) return false;
            }
            else if (string.IsNullOrWhiteSpace(field.Value) || field.Value.Length > 300 ||
                (field.Kind == "date" && !DateOnly.TryParseExact(field.Value, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _)))
                return false;
        }
        return true;
    }
}
