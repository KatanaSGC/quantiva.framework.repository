namespace quantiva.framework.repository.DataSource;
using Microsoft.Extensions.Logging;
using Dapper;
using quantiva.framework.repository.Connection.UoW;
using System.Data.Common;
using quantiva.framework.repository.Connection;

public class BaseDataSource(ILogger<BaseDataSource> logger, IDatabaseConnection databaseConnection) : IDataSource
{
    public DbConnection dbConnection => databaseConnection.CreateConnection();

    public virtual async Task<int> ExecuteInsert(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);
        return await dbConnection.ExecuteAsync(query, parameters);
    }

    public async Task<List<T>> QueryList<T>(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        var result = await dbConnection.QueryAsync<T>(
            query,
            parameters);

        return result.AsList();
    }

    public async Task<T?> QuerySingle<T>(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await dbConnection.QuerySingleOrDefaultAsync<T>(
            query,
            parameters);
    }

    public async Task<int> ExecuteUpdateDelete(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await dbConnection.ExecuteAsync(query, parameters);
    }

    public async Task<List<T>> QueryList<T>(string query)
    {
        logger.LogInformation("Executing query: {Query}", query);

        var result = await dbConnection.QueryAsync<T>(
            query);

        return result.AsList();
    }

    public async Task<T?> QuerySingle<T>(string query)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await dbConnection.QuerySingleOrDefaultAsync<T>(
            query);
    }
}