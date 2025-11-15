using BeeFocus.Users.Application.Interfaces;
using BeeFocus.Users.Application.Validators;
using BeeFocus.Users.Persistence;
using BeeFocus.Users.Persistence.Repository;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BeeFocus.Users;

public static class UsersModuleExtensions
{
    public static IServiceCollection AddUsersModule(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<UserDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IUserRepository, UserRepository>();

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<UpdateProfileCommandValidator>();

        return services;
    }
}