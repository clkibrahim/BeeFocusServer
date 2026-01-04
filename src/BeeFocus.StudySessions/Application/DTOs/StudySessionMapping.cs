using BeeFocus.StudySessions.Domain.Entities;

namespace BeeFocus.StudySessions.Application.DTOs;

public static class StudySessionMapping
{
    public static StudySessionDto ToDto(this StudySession s)
    {
        return new StudySessionDto
        {
            Id = s.Id,
            SubjectId = s.SubjectId,
            TodoId = s.TodoId,

            StartTime = s.StartTime,
            EndTime = s.EndTime,
            DurationMinutes = s.DurationMinutes,
            DurationGoalMinutes = s.DurationGoalMinutes,

            SessionType = s.SessionType.ToString(),
            Notes = s.Notes
        };
    }

    public static List<StudySessionDto> ToDtoList(this List<StudySession> sessions)
        => sessions.Select(x => x.ToDto()).ToList();
}