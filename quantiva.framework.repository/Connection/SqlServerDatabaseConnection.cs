using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using static quantiva.framework.repository.RepositoryConfig;

namespace quantiva.framework.repository.Connection;

public class SqlServerDatabaseConnection(ConnectionStringSource connectionStringSource, IConfiguration configuration) : DatabaseConnectionBase(connectionStringSource, configuration)
{
    public override DbConnection CreateConnection() => new SqlConnection(ResolveConnectionString());
}
