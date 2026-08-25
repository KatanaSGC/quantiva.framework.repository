using System.Data.Common;
using Microsoft.Extensions.Configuration;
using static quantiva.framework.repository.RepositoryConfig;

namespace quantiva.framework.repository.Connection;

public abstract class DatabaseConnectionBase(ConnectionStringSource connectionStringSource, IConfiguration configuration) : IDatabaseConnection
{
    protected string ResolveConnectionString()
    {
        var connectionString = connectionStringSource == ConnectionStringSource.EnvironmentVariable
            ? Environment.GetEnvironmentVariable("DB_REPOSITORY_CONNECTION")
            : configuration.GetSection("DbRepositoryConnectionString").Value;

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
        }

        return connectionString;
    }

    public abstract DbConnection CreateConnection();
}
