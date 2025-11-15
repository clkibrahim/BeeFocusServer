using MediatR;
using BeeFocus.Auth.Application.DTOs;
namespace BeeFocus.Auth.Application.Commands.Refresh;

public record RefreshCommand(string RefreshToken) : IRequest<AuthResponseDto>;