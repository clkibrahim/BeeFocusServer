using BeeFocus.Subjects.Application.DTOs;
using MediatR;

namespace BeeFocus.Subjects.Application.Queries.GetAllSubjects;

public record GetAllSubjectsQuery : IRequest<List<SubjectDto>>;

