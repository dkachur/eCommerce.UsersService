using eCommerce.UsersService.Application.Errors;
using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Application.Extensions;
using eCommerce.UsersService.Application.RepositoryContracts;
using eCommerce.UsersService.Application.ServiceContracts;
using FluentResults;

namespace eCommerce.UsersService.Application.Services;

internal class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepo;
    private readonly IPasswordHasher _passwordHasher;

    public UsersService(IUsersRepository usersRepository, IPasswordHasher passwordHasher)
    {
        _usersRepo = usersRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<AuthenticationDTO>> Login(LoginDTO loginDto)
    {
        var user = await _usersRepo.GetUser(loginDto.Email);

        if (user is null)
            return Result.Fail<AuthenticationDTO>(new LoginError("Email is invalid."));

        bool isPasswordValid = _passwordHasher.Verify(loginDto.Password, user.PasswordHash);
        if (!isPasswordValid)
            return Result.Fail<AuthenticationDTO>(new LoginError("Password is invalid."));

        return Result.Ok(user.AdaptToAuthenticationDTO());
    }

    public async Task<Result<AuthenticationDTO>> Register(RegisterDTO registerDto)
    {
        string passHash = _passwordHasher.Hash(registerDto.Password);
        var user = registerDto.ToApplicationUser(passHash);
        var addedUser = await _usersRepo.AddUser(user);

        if (addedUser is null)
            return Result.Fail<AuthenticationDTO>(new RegisterError("Registration failed."));

        return Result.Ok(addedUser.AdaptToAuthenticationDTO());
    }

    public async Task<Result<UserDTO>> GetUser(Guid userId)
    {
        var user = await _usersRepo.GetUser(userId);
        if (user is null)
            return Result.Fail<UserDTO>(UserNotFoundError.WithId(userId));

        return Result.Ok(user.AdaptToUserDTO());
    }
}

