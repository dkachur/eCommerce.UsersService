using eCommerce.UsersService.Application.ServiceContracts;
using eCommerce.UsersService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.UsersService.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Adds application services to the dependency injection container.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/> object to add services to.</param>
    /// <returns><see cref="IServiceCollection"/> object for chaining calls.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // TODO: Add services to the IoC container
        services.AddTransient<IUsersService, Services.UsersService>();
        services.AddTransient<IPasswordHasher, BcryptPasswordHasher>();

        return services;
    }
}

