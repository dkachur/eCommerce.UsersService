using eCommerce.API.DTOs;
using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.API.Extensions;
using eCommerce.UsersService.Application.ServiceContracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.UsersService.API.Controller;

/// <summary>
/// Handles user authentication operations such as registration and login.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUsersService _usersService;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;

    /// <summary>
    /// Creates controller
    /// </summary>
    public AuthController(IUsersService usersService,
        IValidator<RegisterRequest> registerValidator, 
        IValidator<LoginRequest> loginValidator)
    {
        _usersService = usersService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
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
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var validationResult = await _registerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return validationResult.ToValidationProblem(this);
        
        var result = await _usersService.Register(request.AdaptToRegisterDTO());
        return result.ToApiResult(this);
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
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return validationResult.ToValidationProblem(this);
          
        var result = await _usersService.Login(request.AdaptToLoginDTO());
        return result.ToApiResult(this);
    }
}

