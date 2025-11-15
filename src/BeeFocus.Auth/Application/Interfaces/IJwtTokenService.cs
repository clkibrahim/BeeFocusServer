using BeeFocus.Users.Domain.Entities;

namespace BeeFocus.Auth.Application.Interfaces;

public interface IJwtTokenService
{
    string CreateAccessToken(User user);
    string CreateRefreshToken();
}