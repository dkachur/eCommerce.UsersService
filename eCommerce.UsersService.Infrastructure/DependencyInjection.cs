using eCommerce.UsersService.Application.RepositoryContracts;
using eCommerce.UsersService.Infrastructure.DbContext;
using eCommerce.UsersService.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Data;

namespace eCommerce.UsersService.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/> object to add services to.</param>
    /// <param name="config">Configuration object to read connection string from.</param>
    /// <returns><see cref="IServiceCollection"/> object for chaining calls.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddTransient<IUsersRepository, UsersRepository>();
        services.AddTransient<DapperDbContext>();
        
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

        string connectionStringTemplate = config.GetConnectionString("Postgres")!;
        string connectionString = connectionStringTemplate
            .Replace("${POSTGRES_HOST}", Environment.GetEnvironmentVariable("POSTGRES_HOST"))
            .Replace("${POSTGRES_PORT}", Environment.GetEnvironmentVariable("POSTGRES_PORT"))
            .Replace("${POSTGRES_DB}", Environment.GetEnvironmentVariable("POSTGRES_DB"))
            .Replace("${POSTGRES_USER}", Environment.GetEnvironmentVariable("POSTGRES_USER"))
            .Replace("${POSTGRES_PASSWORD}", Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"));

        services.AddTransient<IDbConnection>(sp =>
            new NpgsqlConnection(connectionString));

        return services;
    }
}

