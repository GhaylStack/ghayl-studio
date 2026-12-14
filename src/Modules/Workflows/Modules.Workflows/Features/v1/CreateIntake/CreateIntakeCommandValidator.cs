using FluentValidation;
using GhaylStudio.Modules.Workflows.Contracts.v1;

namespace GhaylStudio.Modules.Workflows.Features.v1.CreateIntake;

public sealed class CreateIntakeCommandValidator : AbstractValidator<CreateIntakeCommand>
{
    public CreateIntakeCommandValidator()
    {
        RuleFor(x => x.VersionId).NotEmpty();
        RuleFor(x => x.SubmissionKey).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(240).Must(value => value?.Contains('\0', StringComparison.Ordinal) != true);
        RuleFor(x => x.FormId).NotEqual(Guid.Empty);
        RuleFor(x => x).Must(ValidFields);
    }

    private static bool Label(string? text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 60 && !text.Any(char.IsControl);
    private static bool Key(string? key) => key is { Length: >= 1 and <= 64 } &&
        key.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    private static bool Options(StudioField field)
    {
        if (field.Kind != "choice") return field.Choices is null;
        if (field.Choices is not { Count: >= 2 and <= 20 } choices) return false;
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var en = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var ar = new HashSet<string>(StringComparer.Ordinal);
        return choices.All(c => c != null && Key(c.Key) && keys.Add(c.Key) && Label(c.English) &&
            Label(c.Arabic) && en.Add(c.English.Trim()) && ar.Add(c.Arabic.Trim()));
    }

    private static bool ValidFields(CreateIntakeCommand input)
    {
        if (input.Fields is not { Count: >= 1 and <= 12 } || input.PreviousId == Guid.Empty) return false;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var arabic = new HashSet<string>(StringComparer.Ordinal);
        var seen = new Dictionary<string, StudioField>(StringComparer.Ordinal);
        foreach (var f in input.Fields)
        {
            if (f is null || !Label(f.English) || !Label(f.Arabic) || !names.Add(f.English.Trim()) ||
                !arabic.Add(f.Arabic.Trim()) || f.Kind is not ("text" or "date" or "choice" or "reference") ||
                (f.Key != null && !Key(f.Key)) || !Options(f) || f.RelatedCollection == Guid.Empty ||
                (f.Kind == "reference") != f.RelatedCollection.HasValue) return false;

            bool visible = true;
            if (f.WhenField != null)
            {
                if (!seen.TryGetValue(f.WhenField, out var source) ||
                    (source.HideFromRegister && !f.HideFromRegister) ||
                    source.Choices?.Any(c => c.Key == f.WhenValue) != true) return false;
                visible = source.Value == f.WhenValue;
            }
            else if (f.WhenValue != null) return false;
            if (!seen.TryAdd(f.Key ?? f.English, f)) return false;
            if (input.FormId is null || !visible)
            {
                if (f.Value != null) return false;
                continue;
            }
            if (!f.Required && f.Value is null) continue;
            if (string.IsNullOrWhiteSpace(f.Value) || f.Value.Length > 300 || f.Value.Contains('\0', StringComparison.Ordinal) ||
                (f.Kind == "choice" && !f.Choices!.Any(c => c.Key == f.Value)) ||
                (f.Kind == "reference" && !Guid.TryParseExact(f.Value, "D", out _)) ||
                (f.Kind == "date" && !DateOnly.TryParseExact(f.Value, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _)))
                return false;
        }
        return true;
    }
}
