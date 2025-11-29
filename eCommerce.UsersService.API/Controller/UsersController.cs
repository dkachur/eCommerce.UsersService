using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.API.Extensions;
using eCommerce.UsersService.Application.ServiceContracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
namespace eCommerce.UsersService.API.Controller;

/// <summary>
/// Handles users related operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;
    private readonly IValidator<SyncExternalUserRequest> _syncExternalValidator;

    /// <summary>
    /// Creates controller.
    /// </summary>
    public UsersController(IUsersService usersService, IValidator<SyncExternalUserRequest> syncExternalValidator)
    {
        _usersService = usersService;
        _syncExternalValidator = syncExternalValidator;
    }

    /// <summary>
    /// Retrieves a user with the specified ID.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The user information if found; otherwise, error response.</returns>
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get([FromRoute] Guid userId)
    {
        var result = await _usersService.GetUserAsync(userId);
        return result.ToApiResult(this);
    }

    /// <summary>
    /// Retrieves users with the specified IDs.
    /// </summary>
    /// <param name="userIds">The unique identifiers of the users.</param>
    /// <returns>The users information if found; otherwise, error response.</returns>
    [HttpPost("by-ids")]
    public async Task<IActionResult> GetByIds([FromBody] IEnumerable<Guid> userIds)
    {
        var result = await _usersService.GetUsersByIdsAsync(userIds);
        return result.ToApiResult(this);
    }

    /// <summary>
    /// Synchronizes external user information.
    /// </summary>
    /// <param name="externalUser">The request containing information about external user.</param>
    /// <returns>
    /// The user information with status code 201 Created if external user is new.
    /// The 204 No Content if user information is up to date.
    /// The user information with status code 200 Ok if user was updated.
    /// The error response if request is invalid.
    /// </returns>
    [HttpPost("sync")]
    public async Task<IActionResult> SyncExternalUser([FromBody] SyncExternalUserRequest externalUser)
    {
        var validationResult = await _syncExternalValidator.ValidateAsync(externalUser);
        if (!validationResult.IsValid)
            return validationResult.ToValidationProblem(this);

        var result = await _usersService.SyncExternalUserAsync(externalUser.AdaptToSyncExternalUserDTO());
        return result.ToApiResult(this);
    }
}
