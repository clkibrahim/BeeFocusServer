using BeeFocus.Auth.Domain.Entities;

namespace BeeFocus.Auth.Application.Interfaces;

public interface IAuthRepository
{
    Task SaveRefreshTokenAsync(RefreshToken token);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
}