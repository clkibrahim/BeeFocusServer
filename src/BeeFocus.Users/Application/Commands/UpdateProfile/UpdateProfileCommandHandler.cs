using BeeFocus.Shared.Kernel;
using BeeFocus.Users.Application.DTOs;
using BeeFocus.Users.Application.Interfaces;
using MediatR;

namespace BeeFocus.Users.Application.Commands.UpdateProfile;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result<UserProfileDto>>
{
    private readonly IUserRepository _userRepository;

    public UpdateProfileCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserProfileDto>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        
        if (user is null)
            return Result<UserProfileDto>.Failure("User not found");

        user.FullName = request.FullName;
        await _userRepository.SaveChangesAsync();

        var dto = new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAtUtc = user.CreatedAtUtc
        };

        return Result<UserProfileDto>.Success(dto);
    }
}
