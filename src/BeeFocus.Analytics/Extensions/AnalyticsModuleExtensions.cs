using BeeFocus.Analytics.Application.Queries.GetAllTimeStats;
using Microsoft.Extensions.DependencyInjection;

namespace BeeFocus.Analytics.Extensions;

public static class AnalyticsModuleExtensions
{
    public static IServiceCollection AddAnalyticsModule(this IServiceCollection services)
    {
        // MediatR handlers bu assembly'den otomatik register edilecek
        // Program.cs'de merkezi olarak yapılıyor
        
        return services;
    }
}

