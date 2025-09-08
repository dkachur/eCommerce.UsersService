namespace eCommerce.Application.ServiceContracts;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
