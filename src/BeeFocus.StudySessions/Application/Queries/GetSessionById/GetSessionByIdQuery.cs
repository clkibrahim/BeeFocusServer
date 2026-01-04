using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionById;

public class GetSessionByIdQuery : IRequest<Result<StudySessionDto>>
{
    public Guid UserId { get; set; }
    public Guid SessionId { get; set; }
}