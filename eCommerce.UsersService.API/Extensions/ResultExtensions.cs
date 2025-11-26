using eCommerce.UsersService.API.Controller;
using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Application.Errors;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.UsersService.API.Extensions;

/// <summary>
/// Extension class for <see cref="Result"/>.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts the <see cref="Result"/> object from FluentResults to the corresponding <see cref="IActionResult"/>.
    /// </summary>
    /// <typeparam name="T">The type the result value.</typeparam>
    /// <param name="result">The <see cref="Result"/> object.</param>
    /// <param name="controller">The current controller.</param>
    /// <returns><see cref="IActionResult"/> with the corresponding status code and response body.</returns>
    public static IActionResult ToApiResult<T>(this Result<T> result, ControllerBase controller)
    {
        if (result.IsSuccess)
        {
            if (result.Value is AuthenticationDTO authDto)
                return controller.Ok(authDto.AdaptToAuthResponse());

            if (result.Value is UserDTO userDto)
                return controller.Ok(userDto.AdaptToUserResponse());

            if (result.Value is List<UserDTO> userDtos)
                return controller.Ok(userDtos.AdaptToUserResponseList());

            if (result.Value is SyncUserResultDTO syncResult)
            {
                switch (syncResult.Status)
                {
                    case SyncResultStatus.Created:
                        return controller.CreatedAtAction(
                            nameof(UsersController.Get),
                            new { userId = syncResult.User.UserId },
                            syncResult.User.AdaptToUserResponse());
                    case SyncResultStatus.Updated:
                        return controller.Ok(syncResult.User.AdaptToUserResponse());
                    case SyncResultStatus.Unchanged:
                        return controller.NoContent();
                    default:
                        break;
                }
            }

            return controller.Ok(result.Value);
        }

        return result.ToErrorResult(controller);
    }

    /// <summary>
    /// Converts the <see cref="Result"/> object from FluentResults to the <see cref="IActionResult"/> with <see cref="ErrorResponse"/> as response body.
    /// </summary>
    /// <typeparam name="T">The type the result value.</typeparam>
    /// <param name="result">The <see cref="Result"/> object containing errors.</param>
    /// <param name="controller">The current controller.</param>
    /// <returns><see cref="ObjectResult"/> with the corresponding status code and response body containing error message.</returns>
    private static ObjectResult ToErrorResult<T>(this Result<T> result, ControllerBase controller)
    {
        var error = result.Errors.FirstOrDefault();
        var errorMessages = result.Errors.Select(e => e.Message);
        var details = errorMessages is null ? "An unexpected error occured." : string.Join('|', errorMessages);

        return error switch
        {
            LoginError => controller.Problem(detail: details, statusCode: 400),
            RegisterError => controller.Problem(detail: details, statusCode: 400),
            UserNotFoundError => controller.Problem(detail: details, statusCode: 404),
            UserAlreadyExistsError => controller.Problem(detail: details, statusCode: 400),
            UserRegisteredUsingLocalError => controller.Problem(detail: details, statusCode: 409),
            PersistenceError => controller.Problem(detail: details, statusCode: 500),
            _ => controller.Problem(title: "An unexpected error occured.", detail: details, statusCode: 500)
        };
    }
}

