using BeeFocus.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Auth.Persistence;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RefreshToken>(b =>
        {
            b.HasKey(rt => rt.Id);

            b.Property(rt => rt.Token)
                .IsRequired();

            b.Property(rt => rt.UserId)
                .IsRequired();

            b.Property(rt => rt.ExpiresAt)
                .IsRequired();

            b.HasIndex(rt => rt.Token);
            b.HasIndex(rt => rt.UserId);
        });
    }
}

