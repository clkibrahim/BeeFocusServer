using BeeFocus.Auth.Application.DTOs;
using BeeFocus.Auth.Application.Interfaces;
using BeeFocus.Auth.Domain.Entities;
using BeeFocus.Users.Application.Interfaces;
using MediatR;

namespace BeeFocus.Auth.Application.Commands.Refresh;

public class RefreshCommandHandler : IRequestHandler<RefreshCommand, AuthResponseDto>
{
    private readonly IAuthRepository _authRepo;
    private readonly IUserRepository _userRepo;
    private readonly IJwtTokenService _jwtService;

    public RefreshCommandHandler(
        IAuthRepository authRepo, 
        IUserRepository userRepo, 
        IJwtTokenService jwtService)
    {
        _authRepo = authRepo;
        _userRepo = userRepo;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var old = await _authRepo.GetRefreshTokenAsync(request.RefreshToken)
                  ?? throw new Exception("Invalid refresh token");

        if (old.ExpiresAt < DateTime.UtcNow)
            throw new Exception("Refresh token expired");

        var user = await _userRepo.GetByIdAsync(old.UserId)
                   ?? throw new Exception("User not found");

        // New tokens
        var access = _jwtService.CreateAccessToken(user);
        var refresh = _jwtService.CreateRefreshToken();

        // Save new refresh token
        await _authRepo.SaveRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refresh,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        return new AuthResponseDto
        {
            AccessToken = access,
            RefreshToken = refresh
        };
    }
}