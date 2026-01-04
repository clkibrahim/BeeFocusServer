using BeeFocus.StudySessions.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.StudySessions.Persistence;

public class StudySessionsDbContext : DbContext
{
    public StudySessionsDbContext(DbContextOptions<StudySessionsDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudySession> StudySessions => Set<StudySession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StudySession>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.SessionType).IsRequired();
            entity.Property(x => x.StartTime).IsRequired();
            entity.Property(x => x.EndTime).IsRequired();
            entity.Property(x => x.DurationMinutes).IsRequired();
        });
    }
}