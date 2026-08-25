using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using quantiva.framework.repository.Connection;
using quantiva.framework.repository.Connection.UoW;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Repository;
using quantiva.framework.repository.Service;

namespace quantiva.framework.repository;

public static class RepositoryConfig
{
    public enum DatabaseType
    {
        MySQL,
        SQLServer,
        PostgreSQL,
        Oracle,
        SQLite,
        MariaDB
    }

    public static IServiceCollection AddRepository(this IServiceCollection services,
        IConfiguration configuration,
        DatabaseType databaseType,
        ConnectionStringSource source = ConnectionStringSource.AppSettings,
        bool useUnitOfWork = false)
    {
        var connectionString = source == ConnectionStringSource.EnvironmentVariable
            ? Environment.GetEnvironmentVariable("DB_REPOSITORY_CONNECTION")
            : configuration.GetSection("DbRepositoryConnectionString").Value;

        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'DB_REPOSITORY_CONNECTION' or 'DbRepositoryConnectionString' not found.");

        services.AddSingleton(typeof(ConnectionStringSource), source);

        if (!useUnitOfWork)
            services.AddScoped<IDataSource, BaseDataSource>();
        else
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDataSource, BaseDataSourceUoW>();
        }

        switch (databaseType)
        {
            case DatabaseType.MySQL:
                services.AddScoped<IMasiveService, MySQLMasiveService>();
                services.AddScoped<ISQLRepository, MySQLRepository>();
                services.AddScoped<IDatabaseConnection, MySQLDatabaseConnection>();
                break;
            case DatabaseType.MariaDB:
                services.AddScoped<IMasiveService, MariaDBMasiveService>();
                services.AddScoped<ISQLRepository, MariaDBRepository>();
                services.AddScoped<IDatabaseConnection, MariaDBDatabaseConnection>();
                break;
            case DatabaseType.PostgreSQL:
                services.AddScoped<IMasiveService, PostgreSQLMasiveService>();
                services.AddScoped<ISQLRepository, PostgreSQLRepository>();
                services.AddScoped<IDatabaseConnection, PostgreSQLDatabaseConnection>();
                break;
            case DatabaseType.SQLServer:
                services.AddScoped<IMasiveService, SqlServerMasiveService>();
                services.AddScoped<ISQLRepository, SqlServerRepository>();
                services.AddScoped<IDatabaseConnection, SqlServerDatabaseConnection>();
                break;
            case DatabaseType.Oracle:
                services.AddScoped<IMasiveService, OracleMasiveService>();
                services.AddScoped<ISQLRepository, OracleRepository>();
                services.AddScoped<IDatabaseConnection, OracleDatabaseConnection>();
                break;
            case DatabaseType.SQLite:
                services.AddScoped<IMasiveService, SQLiteMasiveService>();
                services.AddScoped<ISQLRepository, SQLiteRepository>();
                services.AddScoped<IDatabaseConnection, SQLiteDatabaseConnection>();
                break;
            default:
                throw new NotSupportedException($"Database type '{databaseType}' is not supported.");
        }

        return services;
    }

    public enum ConnectionStringSource
    {
        EnvironmentVariable,
        AppSettings
    }
}