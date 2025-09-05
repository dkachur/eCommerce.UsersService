using eCommerce.API.DTOs;
using eCommerce.Application.DTOs;
using eCommerce.Application.Errors;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToApiResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (result.Value is AuthenticationDTO resultValue)
                return new OkObjectResult(resultValue.AdaptToAuthResponse());

            return new OkObjectResult(result.Value);
        }

        return result.ToErrorResult();
    }

    private static IActionResult ToErrorResult<T>(this Result<T> result)
    {
        var error = result.Errors.FirstOrDefault();
        var errorRes = new ErrorResponse(error?.Message ?? "An unexpected error occurred.");

        return error switch
        {
            LoginError => new BadRequestObjectResult(errorRes),
            RegisterError => new BadRequestObjectResult(errorRes),
            _ => new ObjectResult(errorRes)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };
    }
}

