using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence;
using BeeFocus.Subjects.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Analytics.Application.Queries.GetSubjectBreakdown;

public class GetSubjectBreakdownQueryHandler 
    : IRequestHandler<GetSubjectBreakdownQuery, Result<SubjectBreakdownDto>>
{
    private readonly StudySessionsDbContext _sessionsContext;
    private readonly SubjectDbContext _subjectsContext;

    public GetSubjectBreakdownQueryHandler(
        StudySessionsDbContext sessionsContext,
        SubjectDbContext subjectsContext)
    {
        _sessionsContext = sessionsContext;
        _subjectsContext = subjectsContext;
    }

    public async Task<Result<SubjectBreakdownDto>> Handle(
        GetSubjectBreakdownQuery request, 
        CancellationToken cancellationToken)
    {
        // Bu haftanın başlangıcını bul (Pazartesi)
        var today = DateTime.UtcNow.Date;
        var dayOfWeek = (int)today.DayOfWeek;
        var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
        var weekStart = today.AddDays(-daysToSubtract);
        var weekEnd = weekStart.AddDays(7);

        // Bu haftaki oturumları al
        var sessions = await _sessionsContext.StudySessions
            .Where(s => s.UserId == request.UserId 
                     && s.StartTime >= weekStart 
                     && s.StartTime < weekEnd
                     && s.SubjectId != null)
            .ToListAsync(cancellationToken);

        // Subject'leri al
        var subjectIds = sessions.Select(s => s.SubjectId!.Value).Distinct().ToList();
        var subjects = await _subjectsContext.Subjects
            .Where(s => subjectIds.Contains(s.Id))
            .ToListAsync(cancellationToken);

        // Gruplama
        var subjectStats = sessions
            .GroupBy(s => s.SubjectId!.Value)
            .Select(g =>
            {
                var subject = subjects.FirstOrDefault(s => s.Id == g.Key);
                return new SubjectStatDto
                {
                    SubjectId = g.Key,
                    SubjectName = subject?.Name ?? "Bilinmeyen",
                    TotalMinutes = g.Sum(s => s.DurationMinutes)
                };
            })
            .OrderByDescending(s => s.TotalMinutes)
            .ToList();

        var dto = new SubjectBreakdownDto { Subjects = subjectStats };

        return Result<SubjectBreakdownDto>.Success(dto);
    }
}

