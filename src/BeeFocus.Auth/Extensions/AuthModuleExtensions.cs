using BeeFocus.Auth.Application.Behaviors;
using BeeFocus.Auth.Application.Interfaces;
using BeeFocus.Auth.Application.Validators;
using BeeFocus.Auth.Infrastructure.Repository;
using BeeFocus.Auth.Infrastructure.Services;
using BeeFocus.Auth.Persistence;
using BeeFocus.Shared.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BeeFocus.Auth;

public static class AuthModuleExtensions
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services, string connectionString)
    {
        // Database
        services.AddDbContext<AuthDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        // Infrastructure services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthRepository, AuthRepository>();

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>();

        // MediatR Pipeline Behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}