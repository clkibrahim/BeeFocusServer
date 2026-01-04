using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Domain.Enums;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.StartSession;

public class StartSessionCommand : IRequest<Result<Guid>>
{
    public Guid UserId { get; set; }
    public Guid? SubjectId { get; set; }
    public Guid? TodoId { get; set; }
    

    public StudySessionType SessionType { get; set; } = StudySessionType.Stopwatch;

    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public int? DurationGoalMinutes { get; set; }

}