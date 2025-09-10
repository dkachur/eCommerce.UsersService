using Npgsql;
using System.Data;

namespace eCommerce.UsersService.API.Extensions.Services;

/// <summary>
/// Etension class for <see cref="IServiceCollection"/>.
/// </summary>
public static class DatabaseServiceCollectionExtensions
{
    /// <summary>
    /// Adds postgres database connection to dependency injection container
    /// </summary>
    /// <param name="services">Service collection object to add services to.</param>
    /// <param name="config">Configuration object to read connection string from.</param>
    /// <returns><see cref="IServiceCollection"/> object for chaining calls.</returns>
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration config)
    {
        services.AddTransient<IDbConnection>(sp =>
            new NpgsqlConnection(config.GetConnectionString("Postgres")));

        return services;
    }
}

