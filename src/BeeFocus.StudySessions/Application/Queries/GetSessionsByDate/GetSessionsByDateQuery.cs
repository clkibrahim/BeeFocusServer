using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsByDate;

public class GetSessionsByDateQuery : IRequest<Result<List<StudySessionDto>>>
{
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
}