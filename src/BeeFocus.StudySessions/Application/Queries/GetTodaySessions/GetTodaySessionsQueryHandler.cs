using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetTodaySessions;

public class GetTodaySessionsQueryHandler 
    : IRequestHandler<GetTodaySessionsQuery, Result<List<StudySessionDto>>>
{
    private readonly StudySessionRepository _repository;

    public GetTodaySessionsQueryHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<StudySessionDto>>> Handle(GetTodaySessionsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        var sessions = await _repository.GetByDateAsync(request.UserId, today);

        return Result<List<StudySessionDto>>.Success(sessions.ToDtoList());
    }
}