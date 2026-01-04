using FluentValidation;
using BeeFocus.StudySessions.Application.Commands.StartSession;

namespace BeeFocus.StudySessions.Application.Validators;

public class StartSessionCommandValidator : AbstractValidator<StartSessionCommand>
{
    public StartSessionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(x => x.SessionType)
            .IsInEnum()
            .WithMessage("Invalid SessionType.");

        RuleFor(x => x.DurationGoalMinutes)
            .GreaterThan(0)
            .When(x => x.DurationGoalMinutes.HasValue)
            .WithMessage("DurationGoalMinutes must be greater than 0.");

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("StartTime is required.");
    }
}

