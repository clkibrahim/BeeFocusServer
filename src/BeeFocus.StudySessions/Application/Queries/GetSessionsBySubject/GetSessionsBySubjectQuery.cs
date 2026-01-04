using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Application.DTOs;
using MediatR;

namespace BeeFocus.StudySessions.Application.Queries.GetSessionsBySubject;

public class GetSessionsBySubjectQuery : IRequest<Result<List<StudySessionDto>>>
{
    public Guid UserId { get; set; }
    public Guid SubjectId { get; set; }
}