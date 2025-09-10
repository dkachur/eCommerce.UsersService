using FluentValidation;

namespace eCommerce.UsersService.API.Extensions.Services;

/// <summary>
/// Etension class for <see cref="IServiceCollection"/>.
/// </summary>
public static class ValidatorServiceCollectionExtensions
{
    /// <summary>
    /// Add FluentValidation validators to dependecy injection container and configures its culture.
    /// </summary>
    /// <param name="services">Service collection object to add services to.</param>
    /// <returns><see cref="IServiceCollection"/> object for chaining calls.</returns>
    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<Program>();
        ValidatorOptions.Global.LanguageManager.Culture = new System.Globalization.CultureInfo("en-US");

        return services;
    }
}
