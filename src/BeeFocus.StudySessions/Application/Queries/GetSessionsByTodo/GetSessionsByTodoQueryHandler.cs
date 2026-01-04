using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsByTodo;

public class GetSessionsByTodoQueryHandler 
    : IRequestHandler<GetSessionsByTodoQuery, Result<List<StudySessionDto>>>
{
    private readonly StudySessionRepository _repository;

    public GetSessionsByTodoQueryHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<StudySessionDto>>> Handle(GetSessionsByTodoQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _repository.GetByTodoAsync(request.UserId, request.TodoId);

        return Result<List<StudySessionDto>>.Success(sessions.ToDtoList());
    }
}