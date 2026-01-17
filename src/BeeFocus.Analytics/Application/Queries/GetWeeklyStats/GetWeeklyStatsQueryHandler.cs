using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Analytics.Application.Queries.GetWeeklyStats;

public class GetWeeklyStatsQueryHandler 
    : IRequestHandler<GetWeeklyStatsQuery, Result<WeeklyStatsDto>>
{
    private readonly StudySessionsDbContext _context;

    public GetWeeklyStatsQueryHandler(StudySessionsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WeeklyStatsDto>> Handle(
        GetWeeklyStatsQuery request, 
        CancellationToken cancellationToken)
    {
        // Bu haftanın başlangıcını bul (Pazartesi)
        var today = DateTime.UtcNow.Date;
        var dayOfWeek = (int)today.DayOfWeek;
        var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1; // Pazar=0, Pazartesi=1
        var weekStart = today.AddDays(-daysToSubtract);
        var weekEnd = weekStart.AddDays(7);

        var sessions = await _context.StudySessions
            .Where(s => s.UserId == request.UserId 
                     && s.StartTime >= weekStart 
                     && s.StartTime < weekEnd)
            .ToListAsync(cancellationToken);

        var totalMinutes = sessions.Sum(s => s.DurationMinutes);
        var sessionCount = sessions.Count;
        var longestSession = sessions.Any() ? sessions.Max(s => s.DurationMinutes) : 0;
        
        // Bugüne kadar geçen gün sayısı (ortalama için)
        var daysElapsed = (today - weekStart).Days + 1;
        var averageDaily = daysElapsed > 0 ? totalMinutes / daysElapsed : 0;

        var dto = new WeeklyStatsDto
        {
            TotalMinutes = totalMinutes,
            AverageDailyMinutes = averageDaily,
            LongestSessionMinutes = longestSession,
            SessionCount = sessionCount
        };

        return Result<WeeklyStatsDto>.Success(dto);
    }
}

