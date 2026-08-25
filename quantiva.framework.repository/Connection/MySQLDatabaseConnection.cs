using System.Data.Common;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using static quantiva.framework.repository.RepositoryConfig;

namespace quantiva.framework.repository.Connection;

public class MySQLDatabaseConnection(ConnectionStringSource connectionStringSource, IConfiguration configuration) : DatabaseConnectionBase(connectionStringSource, configuration)
{
    public override DbConnection CreateConnection() => new MySqlConnection(ResolveConnectionString());
}
