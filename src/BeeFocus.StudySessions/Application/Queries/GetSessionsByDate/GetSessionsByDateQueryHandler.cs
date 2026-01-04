using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsByDate;

public class GetSessionsByDateQueryHandler 
    : IRequestHandler<GetSessionsByDateQuery, Result<List<StudySessionDto>>>
{
    private readonly StudySessionRepository _repository;

    public GetSessionsByDateQueryHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<StudySessionDto>>> Handle(GetSessionsByDateQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _repository.GetByDateAsync(request.UserId, request.Date);

        return Result<List<StudySessionDto>>.Success(sessions.ToDtoList());
    }
}