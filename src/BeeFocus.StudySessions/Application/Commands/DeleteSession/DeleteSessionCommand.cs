using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.DeleteSession;

public class DeleteSessionCommand : IRequest<Result<bool>>
{
    public Guid SessionId { get; set; }
    public Guid UserId { get; set; }
}