using BeeFocus.Users.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Users.Persistence;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(u => u.Id);

            b.Property(u => u.Email)
                .IsRequired();

            b.Property(u => u.PasswordHash)
                .IsRequired();
        });
    }
}