using Microsoft.AspNetCore.Mvc;

namespace eCommerce.UsersService.API.Middlewares;

/// <summary>
/// Middleware that handles unhandled exceptions during request processing.
/// Logs exception details and returns a 500 Internal Server Error response.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware logic for the specified <paramref name="httpContext"/>.
    /// Catches unhandled exceptions, logs them, and writes a 500 response.
    /// </summary>
    /// <param name="httpContext">The current HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task Invoke(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError("{ExceptionType}: {ExceptionMessage}",
                    ex.GetType(),
                    ex.Message);

            if (ex.InnerException is not null)
                _logger.LogError("{InnerExceptionType}: {InnerExceptionMessage}",
                    ex.InnerException.GetType(),
                    ex.InnerException.Message);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            var response = new ProblemDetails()
            {
                Title = "An unhandled exception occurred",
                Detail = ex.Message,
                Status = 500
            };
            await httpContext.Response.WriteAsJsonAsync(response);
        }
    }
}

/// <summary>
/// Extension methods for registering <see cref="ExceptionHandlingMiddleware"/> in the pipeline.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>
    /// Adds the <see cref="ExceptionHandlingMiddleware"/> to the application's request pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The same application builder instance for chaining.</returns>
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

