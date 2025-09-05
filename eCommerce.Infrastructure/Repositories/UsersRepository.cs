using eCommerce.Application.RepositoryContracts;
using eCommerce.Domain.Entities;
using eCommerce.Domain.Enums;

namespace eCommerce.Infrastructure.Repositories;
public class UsersRepository : IUsersRepository
{
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        return user;
    }

    public async Task<ApplicationUser?> GetUser(string email, string password)
    {
        return ApplicationUser.New(
            email, 
            password, 
            "Britney", 
            GenderOptions.Male);
    }
}

