namespace TaskManager.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TaskManager.Core.Interfaces;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        services.AddNpgsql<DatabaseContext>(connectionString);

        services
            .AddScoped<ITaskRepository, TaskRepository>()
            .AddScoped<ITaskRelationshipRepository, TaskRelationshipRepository>();

        return services;
    }

    public static async Task SetUpInfrastructure(this IServiceProvider serviceProvider, bool isDevelopment)
    {
        if (!isDevelopment)
        {
            return;
        }

        using var scope = serviceProvider.CreateScope();
        await using var databaseContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        await databaseContext.Database.MigrateAsync();
    }
}
