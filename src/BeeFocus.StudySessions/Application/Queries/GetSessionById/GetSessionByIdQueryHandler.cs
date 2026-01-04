using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionById;

public class GetSessionByIdQueryHandler
    : IRequestHandler<GetSessionByIdQuery, Result<StudySessionDto>>
{
    private readonly StudySessionRepository _repository;

    public GetSessionByIdQueryHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<StudySessionDto>> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await _repository.GetByIdAsync(request.SessionId, request.UserId);

        if (session == null)
            return Result<StudySessionDto>.Failure("Session not found.");

        return Result<StudySessionDto>.Success(session.ToDto());
    }
}