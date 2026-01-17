using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using BeeFocus.StudySessions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Analytics.Application.Queries.GetAllTimeStats;

public class GetAllTimeStatsQueryHandler 
    : IRequestHandler<GetAllTimeStatsQuery, Result<AllTimeStatsDto>>
{
    private readonly StudySessionsDbContext _context;

    public GetAllTimeStatsQueryHandler(StudySessionsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AllTimeStatsDto>> Handle(
        GetAllTimeStatsQuery request, 
        CancellationToken cancellationToken)
    {
        var sessions = await _context.StudySessions
            .Where(s => s.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        var dto = new AllTimeStatsDto
        {
            TotalMinutes = sessions.Sum(s => s.DurationMinutes),
            TotalSessions = sessions.Count
        };

        return Result<AllTimeStatsDto>.Success(dto);
    }
}

