namespace eCommerce.UsersService.API.Extensions.Services;

public static class SwaggerServiceCollectionExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options => options.IncludeXmlComments("api.xml", true));

        return services;
    }
}
