using BeeFocus.Users.Application.Commands.UpdateProfile;
using FluentValidation;

namespace BeeFocus.Users.Application.Validators;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters");
    }
}

