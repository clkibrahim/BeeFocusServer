using BeeFocus.Auth.Application.DTOs;
using BeeFocus.Shared.Interfaces;
using BeeFocus.Users.Application.Interfaces;
using BeeFocus.Users.Domain.Entities;
using MediatR;

namespace BeeFocus.Auth.Application.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponseDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(
        IUserRepository userRepo, 
        IPasswordHasher passwordHasher)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existing = await _userRepo.GetByEmailAsync(request.Email);
        if (existing is not null)
            throw new Exception("Email already exists");

        var user = new User
        {
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();

        return new RegisterResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            Message = "Registration successful. Please login."
        };
    }
}