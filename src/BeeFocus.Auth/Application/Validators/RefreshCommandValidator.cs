using BeeFocus.Auth.Application.Commands.Refresh;
using FluentValidation;

namespace BeeFocus.Auth.Application.Validators;

public class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required");
    }
}

