using MediatR;
using BeeFocus.Auth.Application.DTOs;
namespace BeeFocus.Auth.Application.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;