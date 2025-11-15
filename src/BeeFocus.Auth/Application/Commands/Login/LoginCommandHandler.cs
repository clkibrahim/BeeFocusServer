using BeeFocus.Auth.Application.DTOs;
using BeeFocus.Auth.Application.Interfaces;
using BeeFocus.Auth.Domain.Entities;
using BeeFocus.Shared.Interfaces;
using BeeFocus.Users.Application.Interfaces;
using MediatR;

namespace BeeFocus.Auth.Application.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtService;
    private readonly IAuthRepository _authRepo;

    public LoginCommandHandler(
        IUserRepository userRepo,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtService,
        IAuthRepository authRepo)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _authRepo = authRepo;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email)
                   ?? throw new Exception("Invalid email or password");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new Exception("Invalid email or password");

        var access = _jwtService.CreateAccessToken(user);
        var refresh = _jwtService.CreateRefreshToken();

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