using BeeFocus.Auth.Application.Commands.Login;
using BeeFocus.Auth.Application.Commands.Refresh;
using BeeFocus.Auth.Application.Commands.Register;
using BeeFocus.Auth.Application.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BeeFocus.Auth.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        // POST /api/auth/register
        group.MapPost("/register", async (RegisterCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .WithName("Register")
        .Produces(200)
        .Produces(400);

        // POST /api/auth/login
        group.MapPost("/login", async (LoginCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .WithName("Login")
        .Produces(200)
        .Produces(400);

        // POST /api/auth/refresh
        group.MapPost("/refresh", async (RefreshCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .WithName("RefreshToken")
        .Produces(200)
        .Produces(400);

        // GET /api/auth/me
        group.MapGet("/me", async (HttpContext context, ISender sender) =>
        {
            // JWT'den Sub claim'ini oku - ASP.NET Core'un map ettiği claim type'ını kullan
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (userIdClaim == null)
            {
                // Debug: Hangi claim'ler var göster
                var allClaims = context.User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                return Results.Json(new { 
                    error = "User ID claim not found", 
                    isAuthenticated = context.User.Identity?.IsAuthenticated,
                    availableClaims = allClaims 
                }, statusCode: 401);
            }
            
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Json(new { 
                    error = "Invalid user ID format", 
                    userIdClaim = userIdClaim
                }, statusCode: 400);
            }

            var query = new GetCurrentUserQuery(userId);
            var result = await sender.Send(query);
            
            return Results.Ok(result);
        })
        .WithName("GetCurrentUser")
        .RequireAuthorization()
        .Produces(200)
        .Produces(401);

        return app;
    }
}

