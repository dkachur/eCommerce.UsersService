using eCommerce.UsersService.Application.Errors;
using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Application.Extensions;
using eCommerce.UsersService.Application.RepositoryContracts;
using eCommerce.UsersService.Application.ServiceContracts;
using FluentResults;
using Microsoft.Extensions.Logging;

namespace eCommerce.UsersService.Application.Services;

internal class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UsersService> _logger;

    public UsersService(IUsersRepository usersRepository, IPasswordHasher passwordHasher, ILogger<UsersService> logger)
    {
        _usersRepo = usersRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<AuthenticationDTO>> LoginAsync(LoginDTO loginDto)
    {
        var user = await _usersRepo.GetUserAsync(loginDto.Email);

        if (user is null)
            return Result.Fail<AuthenticationDTO>(new LoginError("Email is invalid."));

        if (user.IsExternal)
            return Result.Fail<AuthenticationDTO>(new LoginError("User is registered using external service."));

        bool isPasswordValid = _passwordHasher.Verify(loginDto.Password, user.PasswordHash!);
        if (!isPasswordValid)
            return Result.Fail<AuthenticationDTO>(new LoginError("Password is invalid."));

        return Result.Ok(user.AdaptToAuthenticationDTO());
    }

    public async Task<Result<AuthenticationDTO>> RegisterAsync(RegisterDTO registerDto)
    {
        string passHash = _passwordHasher.Hash(registerDto.Password);
        var user = registerDto.ToApplicationUser(passHash);
        var addedUser = await _usersRepo.AddUserAsync(user);

        if (addedUser is null)
            return Result.Fail<AuthenticationDTO>(new RegisterError("Registration failed."));

        return Result.Ok(addedUser.AdaptToAuthenticationDTO());
    }

    public async Task<Result<UserDTO>> GetUserAsync(Guid userId)
    {
        var user = await _usersRepo.GetUserAsync(userId);
        if (user is null)
            return Result.Fail<UserDTO>(UserNotFoundError.WithId(userId));

        return Result.Ok(user.AdaptToUserDTO());
    }

    public async Task<Result<List<UserDTO>>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
    {
        var users = await _usersRepo.GetUsersByIdsAsync(userIds);
        return Result.Ok(users.AdaptToUserDTOList());
    }

    public async Task<Result<SyncUserResultDTO>> SyncExternalUserAsync(SyncExternalUserDTO externalUser)
    {
        var users = await _usersRepo.GetUsersByIdOrEmail(externalUser.Id, externalUser.Email);
        var appUser = externalUser.AdaptToApplicationUser();

        var usersMatch = users
            .Where(u => u.Id == externalUser.Id && u.Email == externalUser.Email)
            .ToList();

        if (usersMatch.Count == 0) // Inserting a new external user
        {
            if (users.Any(u => u.Id == externalUser.Id)) // Check for users with current ID 
            {
                _logger.LogWarning("User object with ID '{Id}' already exists in the database",
                    appUser.Id);
                return Result.Fail<SyncUserResultDTO>(UserAlreadyExistsError.WithId(externalUser.Id));
            }

            if (users.Any(u => u.Email == externalUser.Email)) // Check for users with current email 
            {
                _logger.LogWarning("User object with email '{Email}' already exists in the database",
                    appUser.Email);
                return Result.Fail<SyncUserResultDTO>(UserAlreadyExistsError.WithEmail(externalUser.Email));
            }

            var addedUser = await _usersRepo.AddUserAsync(appUser);
            return Result.Ok(new SyncUserResultDTO(addedUser.AdaptToUserDTO(), SyncResultStatus.Created));
        }
        
        if (usersMatch.Count == 1) // Update existing external user
        {
            var existingUser = usersMatch[0];
            if (!existingUser.IsExternal)
                return Result.Fail<SyncUserResultDTO>(UserRegisteredUsingLocalError.WithIdAndEmail(appUser.Id, appUser.Email));
            
            if (!NeedToUpdateExternal(existingUser, appUser))
                return Result.Ok(new SyncUserResultDTO(existingUser.AdaptToUserDTO(), SyncResultStatus.Unchanged));
                
            bool updated = await _usersRepo.UpdateExternalUser(appUser);
            if (!updated)
                return Result.Fail<SyncUserResultDTO>(new PersistenceError($"External user with ID '{appUser.Id}' was not updated."));

            return Result.Ok(new SyncUserResultDTO(appUser.AdaptToUserDTO(), SyncResultStatus.Updated));
        }

        // Conflict: more than 1 match (impossible if DB integrity ok)
        _logger.LogWarning("Found conflict objects in the database that have same ID '{Id}' and email '{Email}'",
            appUser.Id,
            appUser.Email);
        return Result.Fail<SyncUserResultDTO>(new PersistenceError("Cannot update external user due to database having several objects with the same ID and email."));
    }

    private static bool NeedToUpdateExternal(ApplicationUser targetUser, ApplicationUser externalUser)
        => targetUser.AuthProvider != externalUser.AuthProvider
            || targetUser.PersonName != externalUser.PersonName;
}
