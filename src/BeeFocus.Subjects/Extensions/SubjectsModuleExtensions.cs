using BeeFocus.Subjects.Application.Interfaces;
using BeeFocus.Subjects.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BeeFocus.Subjects.Extensions;

public static class SubjectsModuleExtensions
{
    public static IServiceCollection AddSubjectsModule(
        this IServiceCollection services,
        string connectionString)
    {
        // Database
        services.AddDbContext<SubjectDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        // Repository
        services.AddScoped<ISubjectRepository, SubjectRepository>();

        return services;
    }
}

