using BeeFocus.Auth.Application.Interfaces;
using BeeFocus.Auth.Domain.Entities;
using BeeFocus.Auth.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BeeFocus.Auth.Infrastructure.Repository;

public class AuthRepository : IAuthRepository
{
    private readonly AuthDbContext _context;

    public AuthRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task SaveRefreshTokenAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        return await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token && !x.IsRevoked);
    }
}