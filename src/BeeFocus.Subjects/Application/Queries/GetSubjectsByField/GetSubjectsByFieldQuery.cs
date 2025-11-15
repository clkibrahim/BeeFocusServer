using BeeFocus.Subjects.Application.DTOs;
using BeeFocus.Subjects.Domain.Enums;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetSubjectsByField;

public record GetSubjectsByFieldQuery(StudyField Field) : IRequest<List<SubjectDto>>;

