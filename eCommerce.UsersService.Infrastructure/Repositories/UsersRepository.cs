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

    public async Task<ApplicationUser?> AddUserAsync(ApplicationUser user)
    {
        string query = """
            INSERT INTO public.users
            (id, is_external, auth_provider, email, password_hash, person_name, gender)
            VALUES(@Id, @IsExternal, @AuthProvider, @Email, @PasswordHash, @PersonName, @Gender)
            """;

        int rowsAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);
        return rowsAffected > 0 ? user : null;
    }

    public async Task<ApplicationUser?> GetUserAsync(string email)
    {
        string query = """
            SELECT id, is_external, auth_provider, email, password_hash, person_name, gender
            FROM public.users
            WHERE email=@Email
            """;

        var user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new { Email = email });
        return user;
    }

    public async Task<ApplicationUser?> GetUserAsync(Guid userId)
    {
        string query = """
            SELECT id, is_external, auth_provider, email, password_hash, person_name, gender
            FROM public.users
            WHERE id=@UserId
            """;

        var user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new { UserId = userId });
        return user;
    }

    public async Task<List<ApplicationUser>> GetUsersByIdOrEmail(Guid id, string email)
    {
        string query = """
            SELECT id, is_external, auth_provider, email, password_hash, person_name, gender
            FROM public.users
            WHERE id=@Id OR email=@Email
            """;

        var users = await _dbContext.DbConnection.QueryAsync<ApplicationUser>(query, new { Id = id, Email = email });
        return users.ToList();
    }

    public async Task<List<ApplicationUser>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
    {
        string query = """
            SELECT id, is_external, auth_provider, email, password_hash, person_name, gender
            FROM public.users
            WHERE id = ANY(@Ids);
            """;

        var users = await _dbContext.DbConnection.QueryAsync<ApplicationUser>(query, new { Ids = userIds });
        return users.ToList();
    }

    public async Task<bool> UpdateExternalUser(ApplicationUser user)
    {
        string query = """
            UPDATE public.users
            SET auth_provider=@AuthProvider,
                person_name=@PersonName
            WHERE id=@Id AND email=@Email           
            """;

        int rowsAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);
        return rowsAffected > 0;
    }
}

