using BeeFocus.StudySessions.Endpoints;
using BeeFocus.StudySessions.Persistence;
using BeeFocus.StudySessions.Persistence.Repository;
using BeeFocus.StudySessions.Application.Behaviors;
using BeeFocus.StudySessions.Application.Validators;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BeeFocus.StudySessions.Extensions;

public static class StudySessionsModuleExtensions
{
    public static IServiceCollection AddStudySessionsModule(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<StudySessionsDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<StudySessionRepository>();

        // FluentValidation - validatorları bu assemblyden tara (marker: StartSessionCommandValidator)
        services.AddValidatorsFromAssemblyContaining<StartSessionCommandValidator>();
        
        // MediatR Pipeline Behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }

    public static IEndpointRouteBuilder MapStudySessionsEndpoints(this IEndpointRouteBuilder app)
    {
        StudySessionsEndpoints.MapStudySessionsEndpoints(app);
        return app;
    }
}