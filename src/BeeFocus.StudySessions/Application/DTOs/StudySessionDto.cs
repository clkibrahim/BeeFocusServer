namespace BeeFocus.StudySessions.Application.DTOs;

public class StudySessionDto
{
    public Guid Id { get; set; }
    public Guid? SubjectId { get; set; }
    public Guid? TodoId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public int? DurationGoalMinutes { get; set; }

    public string SessionType { get; set; } = string.Empty;

    public string? Notes { get; set; }
}