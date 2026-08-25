using Dapper;
using Microsoft.Extensions.Logging;
using quantiva.framework.repository.Connection.UoW;

namespace quantiva.framework.repository.DataSource;

public class BaseDataSourceUoW(ILogger<BaseDataSourceUoW> logger, IUnitOfWork unitOfWork) : IDataSource
{
    public virtual async Task<int> ExecuteInsert(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);
        return await unitOfWork.Connection.ExecuteAsync(query, parameters, unitOfWork.Transaction);
    }

    public async Task<List<T>> QueryList<T>(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        var result = await unitOfWork.Connection.QueryAsync<T>(
            query,
            parameters,
            transaction: unitOfWork.Transaction);

        return result.AsList();
    }

    public async Task<T?> QuerySingle<T>(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<T>(
            query,
            parameters,
            transaction: unitOfWork.Transaction);
    }

    public async Task<int> ExecuteUpdateDelete(string query, DynamicParameters parameters)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await unitOfWork.Connection.ExecuteAsync(query, parameters, transaction: unitOfWork.Transaction);
    }

    public async Task<List<T>> QueryList<T>(string query)
    {
        logger.LogInformation("Executing query: {Query}", query);

        var result = await unitOfWork.Connection.QueryAsync<T>(
            query,
            transaction: unitOfWork.Transaction);

        return result.AsList();
    }

    public async Task<T?> QuerySingle<T>(string query)
    {
        logger.LogInformation("Executing query: {Query}", query);

        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<T>(
            query,
            transaction: unitOfWork.Transaction);
    }
}