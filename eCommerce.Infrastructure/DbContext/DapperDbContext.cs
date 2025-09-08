using System.Data;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext
{
    public IDbConnection DbConnection{ get; private set; }

    public DapperDbContext(IDbConnection connection)
    {
        DbConnection = connection;
    }
}

