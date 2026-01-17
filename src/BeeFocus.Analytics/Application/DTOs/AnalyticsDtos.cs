namespace BeeFocus.Analytics.Application.DTOs;

// 1️⃣ GetAllTimeStats Response
public class AllTimeStatsDto
{
    public int TotalMinutes { get; set; }
    public int TotalSessions { get; set; }
}

// 2️⃣ GetWeeklyStats Response
public class WeeklyStatsDto
{
    public int TotalMinutes { get; set; }          // Bu hafta toplam
    public int AverageDailyMinutes { get; set; }   // Ortalama günlük
    public int LongestSessionMinutes { get; set; } // En uzun seans
    public int SessionCount { get; set; }          // Oturum sayısı
}

// 3️⃣ GetDailyBreakdown Response
public class DailyBreakdownDto
{
    public List<DayStatDto> Days { get; set; } = new();
}

public class DayStatDto
{
    public string DayName { get; set; } = string.Empty;  // "Pzt", "Sal", ...
    public int Minutes { get; set; }
}

// 4️⃣ GetSubjectBreakdown Response
public class SubjectBreakdownDto
{
    public List<SubjectStatDto> Subjects { get; set; } = new();
}

public class SubjectStatDto
{
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int TotalMinutes { get; set; }
}

