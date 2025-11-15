using MediatR;
using BeeFocus.Auth.Application.DTOs;
namespace BeeFocus.Auth.Application.Commands.Register;

public record RegisterCommand(string Email, string Password) : IRequest<RegisterResponseDto>;
