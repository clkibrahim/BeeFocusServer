using BeeFocus.Subjects.Application.Interfaces;
using BeeFocus.Subjects.Domain.Entities;
using BeeFocus.Subjects.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Subjects.Persistence;

public class SubjectRepository : ISubjectRepository
{
    private readonly SubjectDbContext _context;

    public SubjectRepository(SubjectDbContext context)
    {
        _context = context;
    }

    public async Task<List<Subject>> GetAllAsync()
    {
        return await _context.Subjects.ToListAsync();
    }

    public async Task<List<Subject>> GetByCategoryAsync(ExamCategory category)
    {
        return await _context.Subjects
            .Where(s => s.Category == category)
            .ToListAsync();
    }

    public async Task<List<Subject>> GetByFieldAsync(StudyField field)
    {
        return await _context.Subjects
            .Where(s => s.Fields.Contains(field.ToString()))
            .ToListAsync();
    }
}