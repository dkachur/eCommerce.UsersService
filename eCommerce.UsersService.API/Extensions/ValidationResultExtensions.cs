using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.UsersService.API.Extensions;

/// <summary>
/// Etension class for <see cref="ValidationResult"/>.
/// </summary>
public static class ValidationResultExtensions
{
    /// <summary>
    /// Retrieves errors from the <see cref="ValidationResult"/> and creates a <see cref="ProblemDetails"/> object with validation errors.
    /// </summary>
    /// <param name="validationResult">The validation result containing validation errors.</param>
    /// <param name="controller">The current controller.</param>
    /// <returns><see cref="IActionResult"/> containing status code <see cref="StatusCodes.Status400BadRequest"/> and response body with errors.</returns>
    public static IActionResult ToValidationProblem(this ValidationResult validationResult, ControllerBase controller)
    {
        foreach(var error in validationResult.Errors)
        {
            controller.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return controller.ValidationProblem(controller.ModelState);
    }
}
