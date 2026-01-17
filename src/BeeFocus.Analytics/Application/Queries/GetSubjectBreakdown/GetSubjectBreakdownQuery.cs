using BeeFocus.Analytics.Application.DTOs;
using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.Analytics.Application.Queries.GetSubjectBreakdown;

public class GetSubjectBreakdownQuery : IRequest<Result<SubjectBreakdownDto>>
{
    public Guid UserId { get; set; }
}

