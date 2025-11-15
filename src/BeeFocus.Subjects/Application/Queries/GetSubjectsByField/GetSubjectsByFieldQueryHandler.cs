using BeeFocus.Subjects.Application.DTOs;
using BeeFocus.Subjects.Application.Interfaces;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetSubjectsByField;

public class GetSubjectsByFieldQueryHandler : IRequestHandler<GetSubjectsByFieldQuery, List<SubjectDto>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetSubjectsByFieldQueryHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<List<SubjectDto>> Handle(GetSubjectsByFieldQuery request, CancellationToken cancellationToken)
    {
        var subjects = await _subjectRepository.GetByFieldAsync(request.Field);

        return subjects.Select(s => new SubjectDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Fields = s.GetFields().ToList()
        }).ToList();
    }
}


