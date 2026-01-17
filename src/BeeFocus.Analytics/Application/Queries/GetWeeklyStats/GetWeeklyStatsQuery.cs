using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.Analytics.Application.Queries.GetWeeklyStats;

public class GetWeeklyStatsQuery : IRequest<Result<WeeklyStatsDto>>
{
    public Guid UserId { get; set; }
}

