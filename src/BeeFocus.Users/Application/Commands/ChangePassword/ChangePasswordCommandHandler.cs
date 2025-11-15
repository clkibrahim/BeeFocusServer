using BeeFocus.Shared.Kernel;
using BeeFocus.Shared.Interfaces;
using BeeFocus.Users.Application.Interfaces;
using MediatR;

namespace BeeFocus.Users.Application.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result<bool>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public ChangePasswordCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        
        if (user is null)
            return Result<bool>.Failure("User not found");

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            return Result<bool>.Failure("Current password is incorrect");

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        await _userRepository.SaveChangesAsync();

        return Result<bool>.Success(true);
    }
}
