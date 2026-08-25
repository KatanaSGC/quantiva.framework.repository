using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using static quantiva.framework.repository.RepositoryConfig;

namespace quantiva.framework.repository.Connection;

public class OracleDatabaseConnection(ConnectionStringSource connectionStringSource, IConfiguration configuration) : DatabaseConnectionBase(connectionStringSource, configuration)
{
    public override DbConnection CreateConnection() => new OracleConnection(ResolveConnectionString());
}
