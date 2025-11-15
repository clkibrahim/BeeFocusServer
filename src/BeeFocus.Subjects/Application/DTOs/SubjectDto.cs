using BeeFocus.Subjects.Domain.Enums;

namespace BeeFocus.Subjects.Application.DTOs;

public class SubjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ExamCategory Category { get; set; }
    public List<StudyField> Fields { get; set; } = new();
}