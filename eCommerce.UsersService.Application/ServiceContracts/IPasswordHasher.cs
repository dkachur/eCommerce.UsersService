namespace eCommerce.UsersService.Application.ServiceContracts;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
