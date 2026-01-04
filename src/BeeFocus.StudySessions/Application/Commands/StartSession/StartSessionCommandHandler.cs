using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.Commands.StartSession;
using BeeFocus.StudySessions.Domain.Entities;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.StartSession;

public class StartSessionCommandHandler 
    : IRequestHandler<StartSessionCommand, Result<Guid>>
{
    private readonly StudySessionRepository _repository;

    public StartSessionCommandHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Guid>> Handle(StartSessionCommand request, CancellationToken cancellationToken)
    {
        var session = new StudySession
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            SubjectId = request.SubjectId,
            TodoId = request.TodoId,
            SessionType = request.SessionType,
            StartTime = request.StartTime,
            EndTime = request.StartTime,  // finish'te güncellenecek
            DurationMinutes = 0,
            DurationGoalMinutes = request.DurationGoalMinutes,   
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(session);

        return Result<Guid>.Success(session.Id);
    }
}