using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Reflection;
using Dapper;
using MySql.Data.MySqlClient;

namespace quantiva.framework.repository;

public class DbRepository(string connectionString) : IDbRepository
{
    private IDictionary<string, object?> RemoveKeyFromDictionary<T>(IDictionary<string, object?> dictionary)
    {
        var entityType = typeof(T);
        var properties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var keys = properties.Where(x => x.GetCustomAttribute<DatabaseGeneratedAttribute>() != null);
        foreach (var key in keys) dictionary.Remove(key.Name);
        return dictionary;
    }

    private IDictionary<string, object?> FindKeyField<T>(IDictionary<string, object?> dictionary)
    {
        var entityType = typeof(T);
        var properties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var keys = properties.Where(x => x.GetCustomAttribute<KeyAttribute>() != null);

        return keys.ToDictionary(key => key.Name, key => dictionary[key.Name]);
    }

    public async Task<int> InsertAsync<T>(T entity, string? database = null)
    {
        var generateInsert = BaseRepository.GenerateInsert<T>(database!);
        var generateDictionaryValues = BaseRepository.ToDictionary(entity!);
        var keyRemovedDictionary = RemoveKeyFromDictionary<T>(generateDictionaryValues);
        var generateParameters = BaseRepository.ToParameters(keyRemovedDictionary!);
        return await ExecuteInsert(generateInsert, generateParameters);
    }

    public async Task<int> UpdateAsync<T>(T entity, string? database = null)
    {
        var generateUpdate = BaseRepository.GenerateUpdate<T>(database!);
        var generateDictionaryValues = BaseRepository.ToDictionary(entity!);
        var keyRemovedDictionary = RemoveKeyFromDictionary<T>(generateDictionaryValues);
        var generateWhereParams = BaseRepository.GenerateWhereParams(keyRemovedDictionary);
        var generateParameters = BaseRepository.ToParameters(generateDictionaryValues!);
        var query = $"{generateUpdate} {generateWhereParams}";
        return await ExecuteInsert(query, generateParameters);
    }

    public async Task<int> DeleteAsync<T>(T entity, string? database = null)
    {
        var generateDelete = BaseRepository.GenerateDelete<T>(database);
        var generateDictionaryValues = BaseRepository.ToDictionary(entity!);
        var findKeyDictionary = FindKeyField<T>(generateDictionaryValues);
        var generateWhereParams = BaseRepository.GenerateWhereParams(findKeyDictionary);
        var query = $"{generateDelete} {generateWhereParams}";
        var parameters = BaseRepository.ToParameters(findKeyDictionary!);
        return await ExecuteUpdateDelete(query, parameters);
    }

    public async Task<IEnumerable<T>> GetAllAsync<T>()
        => await GetAllAsync<T>(null, null);

    public async Task<IEnumerable<T>> GetAllAsync<T>(string database)
        => await GetAllAsync<T>(database, null);

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey)
        => await GetAllAsync<T>(page, pageSize, orderKey, database: null);

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, string? database)
    {
        var generateSelect = BaseRepository.GenerateSelect<T>(database);
        generateSelect += $" ORDER BY {orderKey} LIMIT {pageSize} OFFSET {(page - 1) * pageSize}";

        return await ExecuteSelectList<T>(generateSelect);
    }

    public Task<IEnumerable<T>> GetAllAsync<T>(params (string, object)[]? parameters)
        => GetAllAsync<T>(null, parameters);

    public async Task<IEnumerable<T>> GetAllAsync<T>(string? database, params (string, object)[]? parameters)
    {
        var generateSelect = BaseRepository.GenerateSelect<T>(database);
        var where = "";
        var dynamicParameters = new DynamicParameters();

        if (parameters is not null)
        {
            where = BaseRepository.GenerateWhereParams(parameters);
            dynamicParameters = BaseRepository.ToParameters(parameters);
        }

        var query = parameters is not null ? $"{generateSelect} {where}" : generateSelect;

        return parameters is not null
            ? await ExecuteSelectList<T>(query, dynamicParameters)
            : await ExecuteSelectList<T>(query);
    }

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey,
        params (string, object)[]? parameters)
        => await GetAllAsync<T>(page, pageSize, orderKey, null, parameters);

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, string? database,
        params (string, object)[]? parameters)
    {
        var generateSelect = BaseRepository.GenerateSelect<T>(database);
        var where = "";
        var dynamicParameters = new DynamicParameters();

        if (parameters is not null)
        {
            where = BaseRepository.GenerateWhereParams(parameters);
            dynamicParameters = BaseRepository.ToParameters(parameters);
        }

        var query = parameters is not null ? $"{generateSelect} {where}" : generateSelect;
        query += $" ORDER BY {orderKey} LIMIT {pageSize} OFFSET {(page - 1) * pageSize}";

        return parameters is not null
            ? await ExecuteSelectList<T>(query, dynamicParameters)
            : await ExecuteSelectList<T>(query);
    }

    public async Task<T?> GetAsync<T>(params (string, object)[]? parameters)
        => await GetAsync<T>(null, parameters);

    public async Task<T?> GetAsync<T>(string? database, params (string, object)[]? parameters)
    {
        var generateSelect = BaseRepository.GenerateSelect<T>(database);
        var where = "";
        var dynamicParameters = new DynamicParameters();

        if (parameters is not null)
        {
            where = BaseRepository.GenerateWhereParams(parameters);
            dynamicParameters = BaseRepository.ToParameters(parameters);
        }

        var query = parameters is not null ? $"{generateSelect} {where}" : generateSelect;

        return parameters is not null
            ? await ExecuteSelect<T>(query, dynamicParameters)
            : await ExecuteSelect<T>(query);
    }

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, params (string, DbOperator, object)[] parameters)
        => await GetAllAsync<T>(page, pageSize, orderKey, null, parameters);

    public async Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, string? database,
        params (string, DbOperator, object)[] parameters)
    {
        var generateSelect = BaseRepository.GenerateSelect<T>(database);
        var where = BaseRepository.GenerateWhereParams(parameters);
        var dynamicParameters = BaseRepository.ToParameters(parameters);
        var query = $"{generateSelect} {where}";
        query += $" ORDER BY {orderKey} LIMIT {pageSize} OFFSET {(page - 1) * pageSize}";
        return await ExecuteSelectList<T>(query, dynamicParameters);
    }

    private async Task<int> ExecuteInsert(string query, DynamicParameters parameters)
    {
        using var command = CreateConnection(connectionString);
        try
        {
            return await command.QuerySingleOrDefaultAsync<int>(query, parameters);
        }
        finally
        {
            command.Close();
        }
    }

    private async Task<int> ExecuteUpdateDelete(string query, DynamicParameters parameters)
    {
        using var command = CreateConnection(connectionString);
        try
        {
            return await command.ExecuteAsync(query, parameters);
        }
        finally
        {
            command.Close();
        }
    }

    private async Task<T?> ExecuteSelect<T>(string query, DynamicParameters? parameters = null)
    {
        using var command = CreateConnection(connectionString);
        try
        {
            return parameters is not null
                ? await command.QuerySingleOrDefaultAsync<T>(query, parameters)
                : await command.QuerySingleOrDefaultAsync<T>(query);
        }
        finally
        {
            command.Close();
        }
    }
    
    public bool ValidateConnection()
    {
        try
        {
            using var command = CreateConnection(connectionString);
            command.Close();
            
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<int> Count<T>()
        => await Count<T>(null, ((string, object)[]?)null);

    public async Task<int> Count<T>(params (string, object)[]? parameters)
        => await Count<T>(null, parameters);

    public async Task<int> Count<T>(params (string, DbOperator, object)[] parameters)
        => await Count<T>(null, parameters);

    public async Task<int> Count<T>(string? database, params (string, object)[]? parameters)
    {
        var generateSql = BaseRepository.GenerateCount<T>(database);
        var where = "";
        var dynamicParameters = new DynamicParameters();

        if (parameters is not null)
        {
            where = BaseRepository.GenerateWhereParams(parameters);
            dynamicParameters = BaseRepository.ToParameters(parameters);
        }

        var query = parameters is not null ? $"{generateSql} {where}" : generateSql;
        
        return parameters is not null 
            ? await ExecuteSelect<int>(query, dynamicParameters)
            : await ExecuteSelect<int>(query);
    }
    
    public async Task<int> Count<T>(string? database, params (string, DbOperator, object)[]? parameters)
    {
        var generateSql = BaseRepository.GenerateCount<T>(database);
        var where = "";
        var dynamicParameters = new DynamicParameters();

        if (parameters is not null)
        {
            where = BaseRepository.GenerateWhereParams(parameters);
            dynamicParameters = BaseRepository.ToParameters(parameters);
        }

        var query = parameters is not null ? $"{generateSql} {where}" : generateSql;
        
        return parameters is not null 
            ? await ExecuteSelect<int>(query, dynamicParameters)
            : await ExecuteSelect<int>(query);
    }

    private async Task<List<T>> ExecuteSelectList<T>(string query, DynamicParameters? parameters = null!)
    {
        using var command = CreateConnection(connectionString);
        var select = parameters is not null ? await command.QueryAsync<T>(query, parameters)
            : await command.QueryAsync<T>(query);

        return select.ToList();
    }

    private static IDbConnection CreateConnection(string connectionString) => new MySqlConnection(connectionString);
}