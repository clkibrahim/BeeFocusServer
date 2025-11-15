using BeeFocus.Subjects.Domain.Entities;
using BeeFocus.Subjects.Domain.Enums;

namespace BeeFocus.Subjects.Application.Interfaces;

public interface ISubjectRepository
{
    Task<List<Subject>> GetAllAsync();
    Task<List<Subject>> GetByCategoryAsync(ExamCategory category);
    Task<List<Subject>> GetByFieldAsync(StudyField field);
}