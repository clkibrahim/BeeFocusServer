using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.Analytics.Application.Queries.GetDailyBreakdown;

public class GetDailyBreakdownQuery : IRequest<Result<DailyBreakdownDto>>
{
    public Guid UserId { get; set; }
}

