using BeeFocus.StudySessions.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.StudySessions.Persistence.Repository;

public class StudySessionRepository
{
    private readonly StudySessionsDbContext _context;

    public StudySessionRepository(StudySessionsDbContext context)
    {
        _context = context;
    }

    // 🔹 1) Id + UserId ile oturum alma
    public async Task<StudySession?> GetByIdAsync(Guid sessionId, Guid userId)
    {
        return await _context.StudySessions
            .Where(s => s.Id == sessionId && s.UserId == userId)
            .FirstOrDefaultAsync();
    }

    // 🔹 2) Günlük veriler (tarih = yyyy-mm-dd)
    public async Task<List<StudySession>> GetByDateAsync(Guid userId, DateTime date)
    {
        return await _context.StudySessions
            .Where(s => s.UserId == userId && s.StartTime.Date == date.Date)
            .OrderBy(s => s.StartTime)
            .ToListAsync();
    }

    // 🔹 3) Subject’e göre oturum listesi
    public async Task<List<StudySession>> GetBySubjectAsync(Guid userId, Guid subjectId)
    {
        return await _context.StudySessions
            .Where(s => s.UserId == userId && s.SubjectId == subjectId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    // 🔹 4) Todo’ya göre oturum listesi
    public async Task<List<StudySession>> GetByTodoAsync(Guid userId, Guid todoId)
    {
        return await _context.StudySessions
            .Where(s => s.UserId == userId && s.TodoId == todoId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    // 🔹 5) Tarih aralığına göre oturum listesi (haftalık/aylık)
    public async Task<List<StudySession>> GetBetweenDatesAsync(
        Guid userId,
        DateTime start,
        DateTime end)
    {
        return await _context.StudySessions
            .Where(s => s.UserId == userId
                     && s.StartTime >= start
                     && s.StartTime <= end)
            .OrderBy(s => s.StartTime)
            .ToListAsync();
    }

    // 🔹 Oturum ekleme
    public async Task AddAsync(StudySession session)
    {
        await _context.StudySessions.AddAsync(session);
        await _context.SaveChangesAsync();
    }

    // 🔹 Oturumu güncelleme
    public async Task UpdateAsync(StudySession session)
    {
        _context.StudySessions.Update(session);
        await _context.SaveChangesAsync();
    }

    // 🔹 Silme
    public async Task DeleteAsync(StudySession session)
    {
        _context.StudySessions.Remove(session);
        await _context.SaveChangesAsync();
    }
}
