using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Service;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Repository;

public class SQLRepository(IDataSource dataSource,
    IMasiveService masiveService) : ISQLRepository
{
    protected readonly IDataSource DataSource = dataSource;
    protected readonly IMasiveService MasiveService = masiveService;

    public async Task<int> Count<T>(Expression<Func<T, bool>> predicate, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.SelectCount, database);
        return await DataSource.QuerySingle<int>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<int> Count<T>(string? database = null, params (string, object)[]? parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.SelectCount, database, parameters);
        return await DataSource.QuerySingle<int>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<int> Delete<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateDelete(entity, database);
        return await DataSource.ExecuteUpdateDelete(generatedQuery.query, generatedQuery.parameters);
    }

    public virtual async Task<int> Insert<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateInsert(entity, database);
        return await DataSource.QuerySingle<int>($"{generatedQuery.query} RETURNING id;", generatedQuery.parameters);
    }

    public virtual async Task<int> InsertMasive<T>(List<T> entities, string? database = null)
    {
        var (query, parameters) = MasiveService.GenerateInsertQuery(entities, database);
        return await DataSource.ExecuteInsert(query, parameters);
    }

    public async Task<IEnumerable<T>> QueryList<T>(Expression<Func<T, bool>> predicate, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.Select, database);
        return await DataSource.QueryList<T>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<IEnumerable<T>> QueryList<T>(string? database = null, params (string, object)[]? parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.Select, database, parameters);
        return await DataSource.QueryList<T>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<T?> QuerySingle<T>(Expression<Func<T, bool>> predicate, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.Select, database);
        return await DataSource.QuerySingle<T>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<T?> QuerySingle<T>(string? database = null, params (string, object)[]? parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.Select, database, parameters);
        return await DataSource.QuerySingle<T>(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task<int> Update<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateUpdate(entity, database);
        return await DataSource.ExecuteUpdateDelete(generatedQuery.query, generatedQuery.parameters);
    }

    public async Task RawExecute<T>(string query, string database, Expression<Func<T, bool>> predicate)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.RawExecute, database);
        await DataSource.ExecuteUpdateDelete(query, generatedQuery.parameters);
    }

    public async Task RawExecute<T>(string query, string database, params (string, object)[] parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.RawExecute, database, parameters);
        await DataSource.ExecuteUpdateDelete(query, generatedQuery.parameters);
    }

    public async Task<T?> RawQuery<T>(string query, string database, Expression<Func<T, bool>> predicate)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.RawExecute, database);
        var finalQuery = $"{query} {generatedQuery.query}";
        return await DataSource.QuerySingle<T>(finalQuery, generatedQuery.parameters);
    }

    public async Task<T?> RawQuery<T>(string query, string database, params (string, object)[] parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.RawExecute, database, parameters);
        var finalQuery = $"{query} {generatedQuery.query}";
        return await DataSource.QuerySingle<T>(finalQuery, generatedQuery.parameters);
    }

    public async Task<IEnumerable<T>> RawQueryList<T>(string query, string database, Expression<Func<T, bool>> predicate)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery(predicate, SqlGeneratorUtil.QueryType.RawExecute, database);
        var finalQuery = $"{query} {generatedQuery.query}";
        return await DataSource.QueryList<T>(finalQuery, generatedQuery.parameters);
    }

    public async Task<IEnumerable<T>> RawQueryList<T>(string query, string database, params (string, object)[] parameters)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQueryParams<T>(SqlGeneratorUtil.QueryType.RawExecute, database, parameters);
        var finalQuery = $"{query} {generatedQuery.query}";
        return await DataSource.QueryList<T>(finalQuery, generatedQuery.parameters);
    }
}