using MediatR;
using BeeFocus.Auth.Application.DTOs;

namespace BeeFocus.Auth.Application.Queries.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserProfileDto>;

