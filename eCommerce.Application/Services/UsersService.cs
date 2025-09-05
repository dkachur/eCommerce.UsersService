using eCommerce.Application.DTOs;
using eCommerce.Application.Errors;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Application.ServiceContracts;
using FluentResults;

namespace eCommerce.Application.Services;

internal class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepo;

    public UsersService(IUsersRepository usersRepository)
    {
        _usersRepo = usersRepository;
    }

    public async Task<Result<AuthenticationDTO>> Login(LoginDTO loginDto)
    {
        var user = await _usersRepo.GetUser(loginDto.Email, loginDto.Password);

        if (user is null)
            return Result.Fail<AuthenticationDTO>(new LoginError("Email or password is invalid."));

        return Result.Ok(user.AdaptToAuthenticationDTO());
    }

    public async Task<Result<AuthenticationDTO>> Register(RegisterDTO registerDto)
    {
        var user = registerDto.AdaptToApplicationUser();
        var addedUser = await _usersRepo.AddUser(user);

        if (addedUser is null)
            return Result.Fail<AuthenticationDTO>(new RegisterError("Registration failed."));


        return Result.Ok(addedUser.AdaptToAuthenticationDTO());
    }
}

