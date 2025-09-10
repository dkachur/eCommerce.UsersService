using eCommerce.UsersService.Application.RepositoryContracts;
using eCommerce.UsersService.Infrastructure.DbContext;
using eCommerce.UsersService.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.UsersService.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/> object to add services to.</param>
    /// <returns><see cref="IServiceCollection"/> object for chaining calls.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // TODO: Add services to the IoC container
        services.AddTransient<IUsersRepository, UsersRepository>();
        services.AddTransient<DapperDbContext>();
        
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

        return services;
    }
}

