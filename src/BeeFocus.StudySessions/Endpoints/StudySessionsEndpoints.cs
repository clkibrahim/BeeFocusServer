using BeeFocus.StudySessions.Application.Commands.DeleteSession;
using BeeFocus.StudySessions.Application.Commands.FinishSession;
using BeeFocus.StudySessions.Application.Commands.StartSession;
using BeeFocus.StudySessions.Application.Queries.GetSessionById;
using BeeFocus.StudySessions.Application.Queries.GetSessionsByDate;
using BeeFocus.StudySessions.Application.Queries.GetSessionsBySubject;
using BeeFocus.StudySessions.Application.Queries.GetTodaySessions;
// using BeeFocus.StudySessions.Application.Queries.GetSessionsByTodo; // TODO modülü için
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BeeFocus.StudySessions.Endpoints;

public static class StudySessionsEndpoints
{
    public static IEndpointRouteBuilder MapStudySessionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/sessions")
            .WithTags("Study Sessions")
            .RequireAuthorization();

        // ===== COMMANDS =====

        // POST /api/sessions/start - Çalışma oturumu başlat
        group.MapPost("/start", async (StartSessionCommand command, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            command.UserId = userId.Value;
            var result = await sender.Send(command);

            if (!result.IsSuccess)
                return Results.BadRequest(result.Error);

            return Results.Created($"/api/sessions/{result.Value}", result.Value);
        })
        .WithName("StartSession")
        .Produces(201)
        .Produces(400)
        .Produces(401);

        // POST /api/sessions/{sessionId}/finish - Oturumu bitir
        group.MapPost("/{sessionId}/finish", async (Guid sessionId, FinishSessionCommand command, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            command.SessionId = sessionId;
            command.UserId = userId.Value;
            var result = await sender.Send(command);

            if (!result.IsSuccess)
                return Results.BadRequest(result.Error);

            return Results.Ok(result.Value);
        })
        .WithName("FinishSession")
        .Produces(200)
        .Produces(400)
        .Produces(401)
        .Produces(404);

        // DELETE /api/sessions/{sessionId} - Oturumu sil
        group.MapDelete("/{sessionId}", async (Guid sessionId, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var command = new DeleteSessionCommand 
            { 
                SessionId = sessionId, 
                UserId = userId.Value 
            };
            
            var result = await sender.Send(command);

            if (!result.IsSuccess)
                return Results.BadRequest(result.Error);

            return Results.NoContent();
        })
        .WithName("DeleteSession")
        .Produces(204)
        .Produces(400)
        .Produces(401)
        .Produces(404);

        // ===== QUERIES =====

        // GET /api/sessions/{sessionId} - Belirli bir oturumu getir
        group.MapGet("/{sessionId}", async (Guid sessionId, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetSessionByIdQuery 
            { 
                SessionId = sessionId, 
                UserId = userId.Value 
            };
            
            var result = await sender.Send(query);

            if (!result.IsSuccess)
                return Results.NotFound(result.Error);

            return Results.Ok(result.Value);
        })
        .WithName("GetSessionById")
        .Produces(200)
        .Produces(401)
        .Produces(404);

        // GET /api/sessions/today - Bugünün tüm oturumları
        group.MapGet("/today", async (HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetTodaySessionsQuery { UserId = userId.Value };
            var result = await sender.Send(query);

            return Results.Ok(result.Value);
        })
        .WithName("GetTodaySessions")
        .Produces(200)
        .Produces(401);

        // GET /api/sessions/date/{date} - Belirli tarihteki oturumlar (YYYY-MM-DD)
        group.MapGet("/date/{date}", async (DateTime date, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetSessionsByDateQuery 
            { 
                UserId = userId.Value, 
                Date = date 
            };
            
            var result = await sender.Send(query);

            return Results.Ok(result.Value);
        })
        .WithName("GetSessionsByDate")
        .Produces(200)
        .Produces(401);

        // GET /api/sessions/subject/{subjectId} - Derse göre oturumlar
        group.MapGet("/subject/{subjectId}", async (Guid subjectId, HttpContext context, ISender sender) =>
        {
            var userId = GetUserId(context);
            if (userId == null)
                return Results.Unauthorized();

            var query = new GetSessionsBySubjectQuery 
            { 
                UserId = userId.Value, 
                SubjectId = subjectId 
            };
            
            var result = await sender.Send(query);

            return Results.Ok(result.Value);
        })
        .WithName("GetSessionsBySubject")
        .Produces(200)
        .Produces(401);

        // TODO: GET /api/sessions/todo/{todoId} - Todo modülü eklendiğinde aktif edilecek
        // group.MapGet("/todo/{todoId}", async (Guid todoId, HttpContext context, ISender sender) =>
        // {
        //     var userId = GetUserId(context);
        //     if (userId == null)
        //         return Results.Unauthorized();
        //
        //     var query = new GetSessionsByTodoQuery 
        //     { 
        //         UserId = userId.Value, 
        //         TodoId = todoId 
        //     };
        //     
        //     var result = await sender.Send(query);
        //
        //     return Results.Ok(result.Value);
        // })
        // .WithName("GetSessionsByTodo")
        // .Produces(200)
        // .Produces(401);

        return app;
    }

    private static Guid? GetUserId(HttpContext context)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            return null;

        return userId;
    }
}

