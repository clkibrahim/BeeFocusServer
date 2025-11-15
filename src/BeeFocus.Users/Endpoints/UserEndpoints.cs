using BeeFocus.Users.Application.Commands.UpdateProfile;
using BeeFocus.Users.Application.Commands.ChangePassword;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BeeFocus.Users.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        // PUT /api/users/profile
        group.MapPut("/profile", async (UpdateProfileCommand command, HttpContext context, ISender sender) =>
        {
            // Get userId from JWT token
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            // Create command with userId from token
            var updateCommand = new UpdateProfileCommand(userId, command.FullName);
            var result = await sender.Send(updateCommand);

            if (result.IsSuccess)
                return Results.Ok(result.Value);

            return Results.BadRequest(new { error = result.Error });
        })
        .WithName("UpdateProfile")
        .Produces(200)
        .Produces(400)
        .Produces(401);

        // PUT /api/users/password
        group.MapPut("/password", async (ChangePasswordCommand command, HttpContext context, ISender sender) =>
        {
            // Get userId from JWT token
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            // Create command with userId from token
            var changePasswordCommand = new ChangePasswordCommand(userId, command.CurrentPassword, command.NewPassword);
            var result = await sender.Send(changePasswordCommand);

            if (result.IsSuccess)
                return Results.Ok(new { message = "Password changed successfully" });

            return Results.BadRequest(new { error = result.Error });
        })
        .WithName("ChangePassword")
        .Produces(200)
        .Produces(400)
        .Produces(401);

        return app;
    }
}

