using BeeFocus.Subjects.Application.DTOs;
using BeeFocus.Subjects.Application.Interfaces;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetAllSubjects;

public class GetAllSubjectsQueryHandler : IRequestHandler<GetAllSubjectsQuery, List<SubjectDto>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetAllSubjectsQueryHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<List<SubjectDto>> Handle(GetAllSubjectsQuery request, CancellationToken cancellationToken)
    {
        var subjects = await _subjectRepository.GetAllAsync();

        return subjects.Select(s => new SubjectDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Fields = s.GetFields().ToList()
        }).ToList();
    }
}

