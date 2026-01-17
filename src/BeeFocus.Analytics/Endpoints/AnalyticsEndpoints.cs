using BeeFocus.Analytics.Application.Queries.GetAllTimeStats;
using BeeFocus.Analytics.Application.Queries.GetDailyBreakdown;
using BeeFocus.Analytics.Application.Queries.GetSubjectBreakdown;
using BeeFocus.Analytics.Application.Queries.GetWeeklyStats;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BeeFocus.Analytics.Endpoints;

public static class AnalyticsEndpoints
{
    public static IEndpointRouteBuilder MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/analytics")
            .WithTags("Analytics")
            .RequireAuthorization();

        // GET /api/analytics/all-time
        group.MapGet("/all-time", async (ISender sender, HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetAllTimeStatsQuery { UserId = userId.Value };
            var result = await sender.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.BadRequest(result.Error);
        });

        // GET /api/analytics/weekly
        group.MapGet("/weekly", async (ISender sender, HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetWeeklyStatsQuery { UserId = userId.Value };
            var result = await sender.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.BadRequest(result.Error);
        });

        // GET /api/analytics/daily-breakdown
        group.MapGet("/daily-breakdown", async (ISender sender, HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetDailyBreakdownQuery { UserId = userId.Value };
            var result = await sender.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.BadRequest(result.Error);
        });

        // GET /api/analytics/subjects
        group.MapGet("/subjects", async (ISender sender, HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetSubjectBreakdownQuery { UserId = userId.Value };
            var result = await sender.Send(query);

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.BadRequest(result.Error);
        });

        return app;
    }

    private static Guid? GetUserId(HttpContext context)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)
                       ?? context.User.FindFirst("sub");

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return null;

        return userId;
    }
}

