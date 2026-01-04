using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsBySubject;

public class GetSessionsBySubjectQueryHandler 
    : IRequestHandler<GetSessionsBySubjectQuery, Result<List<StudySessionDto>>>
{
    private readonly StudySessionRepository _repository;

    public GetSessionsBySubjectQueryHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<StudySessionDto>>> Handle(GetSessionsBySubjectQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _repository.GetBySubjectAsync(request.UserId, request.SubjectId);

        return Result<List<StudySessionDto>>.Success(sessions.ToDtoList());
    }
}