using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsByTodo;

public class GetSessionsByTodoQuery : IRequest<Result<List<StudySessionDto>>>
{
    public Guid UserId { get; set; }
    public Guid TodoId { get; set; }
}