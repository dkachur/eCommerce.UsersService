using eCommerce.API.Extensions.Services;
using eCommerce.API.Middlewares;
using eCommerce.Application;
using eCommerce.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add Application and Infrastructure services
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// Add Postgres database
builder.Services.AddPostgres(builder.Configuration);

// Add FluentValidation validatiors to services
builder.Services.AddFluentValidation();

// Configure swagger
builder.Services.AddSwaggerDocumentation();

// Configure CORS
builder.Services.AddConfiguredCors(builder.Configuration);

// Add controllers
builder.Services.AddControllers()
    .AddJsonOptions(options 
        => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandlingMiddleware();
app.UseRouting();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
