using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence.Repository;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.FinishSession;

public class FinishSessionCommandHandler 
    : IRequestHandler<FinishSessionCommand, Result<bool>>
{
    private readonly StudySessionRepository _repository;

    public FinishSessionCommandHandler(StudySessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(FinishSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _repository.GetByIdAsync(request.SessionId, request.UserId);

        if (session == null)
            return Result<bool>.Failure("Session not found.");

        // EndTime ve DurationMinutes güncelle
        session.EndTime = request.EndTime;
        session.DurationMinutes = (int)(request.EndTime - session.StartTime).TotalMinutes;
        
        // Kullanıcı not eklediyse güncelle
        if (!string.IsNullOrWhiteSpace(request.Notes))
            session.Notes = request.Notes;
        
        session.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(session);

        return Result<bool>.Success(true);
    }
}