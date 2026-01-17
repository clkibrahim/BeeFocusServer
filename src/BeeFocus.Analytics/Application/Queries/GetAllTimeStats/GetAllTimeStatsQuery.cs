using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.Analytics.Application.Queries.GetAllTimeStats;

public class GetAllTimeStatsQuery : IRequest<Result<AllTimeStatsDto>>
{
    public Guid UserId { get; set; }
}

