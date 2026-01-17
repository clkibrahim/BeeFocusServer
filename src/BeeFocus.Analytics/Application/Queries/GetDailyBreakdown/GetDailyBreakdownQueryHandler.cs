using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Analytics.Application.Queries.GetDailyBreakdown;

public class GetDailyBreakdownQueryHandler 
    : IRequestHandler<GetDailyBreakdownQuery, Result<DailyBreakdownDto>>
{
    private readonly StudySessionsDbContext _context;

    public GetDailyBreakdownQueryHandler(StudySessionsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DailyBreakdownDto>> Handle(
        GetDailyBreakdownQuery request, 
        CancellationToken cancellationToken)
    {
        // Bu haftanın başlangıcını bul (Pazartesi)
        var today = DateTime.UtcNow.Date;
        var dayOfWeek = (int)today.DayOfWeek;
        var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
        var weekStart = today.AddDays(-daysToSubtract);
        var weekEnd = weekStart.AddDays(7);

        var sessions = await _context.StudySessions
            .Where(s => s.UserId == request.UserId 
                     && s.StartTime >= weekStart 
                     && s.StartTime < weekEnd)
            .ToListAsync(cancellationToken);

        // Günlere göre grupla
        var dayNames = new[] { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
        var days = new List<DayStatDto>();

        for (int i = 0; i < 7; i++)
        {
            var currentDay = weekStart.AddDays(i);
            var dayMinutes = sessions
                .Where(s => s.StartTime.Date == currentDay)
                .Sum(s => s.DurationMinutes);

            days.Add(new DayStatDto
            {
                DayName = dayNames[i],
                Minutes = dayMinutes
            });
        }

        var dto = new DailyBreakdownDto { Days = days };

        return Result<DailyBreakdownDto>.Success(dto);
    }
}

