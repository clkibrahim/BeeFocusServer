using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.Users.Application.Commands.ChangePassword;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<Result<bool>>;

