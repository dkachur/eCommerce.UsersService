using eCommerce.Application.DTOs;
using eCommerce.Application.Errors;
using eCommerce.Application.Extensions;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Application.ServiceContracts;
using eCommerce.Domain.Entities;
using FluentResults;

namespace eCommerce.Application.Services;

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
        string passHash = _passwordHasher.Hash(loginDto.Password);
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
}

