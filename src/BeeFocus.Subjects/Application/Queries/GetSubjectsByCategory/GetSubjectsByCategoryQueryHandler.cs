using BeeFocus.Subjects.Application.DTOs;
using BeeFocus.Subjects.Application.Interfaces;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetSubjectsByCategory;

public class GetSubjectsByCategoryQueryHandler : IRequestHandler<GetSubjectsByCategoryQuery, List<SubjectDto>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetSubjectsByCategoryQueryHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<List<SubjectDto>> Handle(GetSubjectsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var subjects = await _subjectRepository.GetByCategoryAsync(request.Category);

        return subjects.Select(s => new SubjectDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Fields = s.GetFields().ToList()
        }).ToList();
    }
}

