using eCommerce.API.Extensions;
using eCommerce.API.Middlewares;
using eCommerce.Application;
using eCommerce.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add Application and Infrastructure services
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddFluentValidation();

// Add controllers
builder.Services.AddControllers()
    .AddJsonOptions(options 
        => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandlingMiddleware();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
