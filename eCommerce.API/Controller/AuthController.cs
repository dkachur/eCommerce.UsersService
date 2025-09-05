using eCommerce.API.DTOs;
using eCommerce.API.Extensions;
using eCommerce.Application.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controller;

/// <summary>
/// Handles user authentication operations such as registration and login
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUsersService _usersService;

    public AuthController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    /// <summary>
    /// Registers a new user with the provided registration data.
    /// </summary>
    /// <param name="request">The registration request containing user details.</param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing the result of the registration operation.
    /// Returns a 200 OK response with authentication data if successful; otherwise, returns error.
    /// </returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _usersService.Register(request.AdaptToRegisterDTO());
        
        return result.ToApiResult();
    }

    /// <summary>
    /// Authenticates a user with the provided login data.
    /// </summary>
    /// <param name="request">The login request containing email and password.</param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing the result of the login operation.
    /// Returns a 200 OK response with authentication data if successful; otherwise, returns error.
    /// </returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _usersService.Login(request.AdaptToLoginDTO());

        return result.ToApiResult();
    }
}

