using BeeFocus.Subjects.Application.DTOs;
using BeeFocus.Subjects.Domain.Enums;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetSubjectsByCategory;

public record GetSubjectsByCategoryQuery(ExamCategory Category) : IRequest<List<SubjectDto>>;

