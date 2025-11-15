using BeeFocus.Subjects.Domain.Entities;
using BeeFocus.Subjects.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Subjects.Persistence
{
    public class SubjectDbContext : DbContext
    {
        public SubjectDbContext(DbContextOptions<SubjectDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subject> Subjects => Set<Subject>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SubjectDbContext).Assembly);

            // Enum to string conversion
            modelBuilder.Entity<Subject>()
                .Property(s => s.Category)
                .HasConversion<string>();

            // Seed data
            modelBuilder.Entity<Subject>().HasData(SubjectsSeed.GetSubjects());
        }
    }
}