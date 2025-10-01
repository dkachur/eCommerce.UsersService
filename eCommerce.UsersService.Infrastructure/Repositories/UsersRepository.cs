using Dapper;
using eCommerce.UsersService.Application.RepositoryContracts;
using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Infrastructure.DbContext;

namespace eCommerce.UsersService.Infrastructure.Repositories;
public class UsersRepository : IUsersRepository
{
    private readonly DapperDbContext _dbContext;

    public UsersRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        string query = """
            INSERT INTO public.users
            (id, email, password_hash, person_name, gender)
            VALUES(@Id, @Email, @PasswordHash, @PersonName, @Gender)
            """;

        int rowsAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);
        return rowsAffected > 0 ? user : null;
    }

    public async Task<ApplicationUser?> GetUser(string email)
    {
        string query = """
            SELECT * FROM public.users
            WHERE email=@Email
            """;

        var user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new { Email = email });
        return user;
    }

    public async Task<ApplicationUser?> GetUser(Guid userId)
    {
        string query = """
            SELECT * FROM public.users
            WHERE id=@UserId
            """;

        var user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new { UserId = userId });
        return user;
    }
}

