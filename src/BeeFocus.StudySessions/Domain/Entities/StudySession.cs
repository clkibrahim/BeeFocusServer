using BeeFocus.StudySessions.Domain.Enums;

namespace BeeFocus.StudySessions.Domain.Entities;

public class StudySession
{
    public Guid Id { get; set; }

    // İlişkiler
    public Guid UserId { get; set; }          // Oturumu açan kullanıcı
    public Guid? SubjectId { get; set; }      // İsterse ders seçebilir (serbest çalışma için null olabilir)
    public Guid? TodoId { get; set; }         // İsterse todo seçebilir (opsiyonel)

    // Temel çalışma bilgileri
    public StudySessionType SessionType { get; set; } = StudySessionType.Stopwatch;

    public DateTime StartTime { get; set; }   // Çalışmanın başladığı zaman (UTC tutmanı öneririm)
    public DateTime EndTime { get; set; }     // Bittiği zaman
    public int DurationMinutes { get; set; }  // (EndTime - StartTime)’den hesaplanıp set edilecek

    public int? DurationGoalMinutes { get; set; }    // Countdown modu için hedef süre

    public string? Notes { get; set; }        // İsterse kullanıcı not yazabilir (opsiyonel)

    // Tracking
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}