using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Npgsql;
using static quantiva.framework.repository.RepositoryConfig;

namespace quantiva.framework.repository.Connection;

public class PostgreSQLDatabaseConnection(ConnectionStringSource connectionStringSource, IConfiguration configuration) : DatabaseConnectionBase(connectionStringSource, configuration)
{
    public override DbConnection CreateConnection() => new NpgsqlConnection(ResolveConnectionString());
}
