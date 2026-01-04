using FluentValidation;
using BeeFocus.StudySessions.Application.Commands.FinishSession;

namespace BeeFocus.StudySessions.Application.Validators;

public class FinishSessionCommandValidator : AbstractValidator<FinishSessionCommand>
{
    public FinishSessionCommandValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty()
            .WithMessage("SessionId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(x => x.EndTime)
            .NotEmpty()
            .WithMessage("EndTime is required.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters.");
    }
}

