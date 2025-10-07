using eCommerce.UsersService.API.Extensions;
using eCommerce.UsersService.Application.ServiceContracts;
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

    /// <summary>
    /// Creates controller.
    /// </summary>
    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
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
}
