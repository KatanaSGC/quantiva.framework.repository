using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace quantiva.framework.repository;

public static class RepositoryConfig
{
    public static IServiceCollection AddRepository(this IServiceCollection services, 
        IConfiguration configuration,
        ConnectionStringSource source = ConnectionStringSource.AppSettings)
    {
        var connectionString = source == ConnectionStringSource.EnvironmentVariable 
            ? Environment.GetEnvironmentVariable("DbRepositoryConnectionString")
            : configuration.GetSection("DbRepositoryConnectionString").Value;

        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'DbRepositoryConnectionString' not found.");
        
        services.AddScoped<IDbRepository, DbRepository>(_ => new DbRepository(connectionString));
        
        return services;
    }
    
    public enum ConnectionStringSource
    {
        EnvironmentVariable,
        AppSettings
    }
}