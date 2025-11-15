using BeeFocus.Shared.Kernel;
using BeeFocus.Users.Application.DTOs;
using MediatR;

namespace BeeFocus.Users.Application.Commands.UpdateProfile;

public record UpdateProfileCommand(Guid UserId, string? FullName) : IRequest<Result<UserProfileDto>>;

