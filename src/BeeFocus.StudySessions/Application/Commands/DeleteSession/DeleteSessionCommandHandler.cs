using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.DeleteSession;

public class DeleteSessionCommandHandler 
    : IRequestHandler<DeleteSessionCommand, Result<bool>>
{
    private readonly StudySessionRepository _repository;

    public DeleteSessionCommandHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _repository.GetByIdAsync(request.SessionId, request.UserId);

        if (session == null)
            return Result<bool>.Failure("Session not found.");

        await _repository.DeleteAsync(session);

        return Result<bool>.Success(true);
    }
}