using BeeFocus.Subjects.Application.Queries.GetAllSubjects;
using BeeFocus.Subjects.Application.Queries.GetSubjectsByCategory;
using BeeFocus.Subjects.Application.Queries.GetSubjectsByField;
using BeeFocus.Subjects.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BeeFocus.Subjects.Endpoints;

public static class SubjectsEndpoints
{
    public static IEndpointRouteBuilder MapSubjectsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/subjects")
            .WithTags("Subjects");

        // GET /api/subjects
        group.MapGet("/", async (ISender sender) =>
        {
            var query = new GetAllSubjectsQuery();
            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetAllSubjects")
        .Produces(200);

        // GET /api/subjects/category/{category}
        group.MapGet("/category/{category}", async (ExamCategory category, ISender sender) =>
        {
            var query = new GetSubjectsByCategoryQuery(category);
            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetSubjectsByCategory")
        .Produces(200);

        // GET /api/subjects/field/{field}
        group.MapGet("/field/{field}", async (StudyField field, ISender sender) =>
        {
            var query = new GetSubjectsByFieldQuery(field);
            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetSubjectsByField")
        .Produces(200);

        return app;
    }
}