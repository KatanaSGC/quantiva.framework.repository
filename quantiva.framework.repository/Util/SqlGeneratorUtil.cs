using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Dapper;

namespace quantiva.framework.repository.Util;

public class SqlGeneratorUtil
{
    public enum QueryType
    {
        Select,
        Insert,
        Update,
        Delete,
        SelectCount,
        RawExecute
    }

    public static (string query, DynamicParameters parameters) GenerateQuery<T>(Expression<Func<T, bool>>? predicate, QueryType queryType, string? db = null)
    {
        var whereClause = string.Empty;

        if (predicate is not null)
            whereClause = ExpressionUtil.GenerateWhereClause(predicate).whereClause;

        return queryType switch
        {
            QueryType.Select => (GenerateSelect<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ExpressionUtil.GenerateWhereClause(predicate!).parameters),
            QueryType.Insert => (GenerateInsert<T>(db), new DynamicParameters()),
            QueryType.Update => (GenerateUpdate<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ExpressionUtil.GenerateWhereClause(predicate!).parameters),
            QueryType.Delete => (GenerateDelete<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ExpressionUtil.GenerateWhereClause(predicate!).parameters),
            QueryType.SelectCount => (GenerateSelectCount<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ExpressionUtil.GenerateWhereClause(predicate!).parameters),
            QueryType.RawExecute => (whereClause, ExpressionUtil.GenerateWhereClause(predicate!).parameters),
            _ => throw new ArgumentOutOfRangeException(nameof(queryType), queryType, null)
        };
    }

    public static (string query, DynamicParameters parameters) GenerateQueryParams<T>(QueryType queryType, string? db = null, params (string, object)[]? parameters)
    {
        var whereClause = string.Empty;

        if (parameters is not null && parameters.Length > 0)
            whereClause = ParameterUtil.GenerateWhereParams(parameters).whereClause;

        return queryType switch
        {
            QueryType.Select => (GenerateSelect<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ParameterUtil.GenerateWhereParams(parameters!).parameters),
            QueryType.Insert => (GenerateInsert<T>(db), new DynamicParameters()),
            QueryType.Update => (GenerateUpdate<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ParameterUtil.GenerateWhereParams(parameters!).parameters),
            QueryType.Delete => (GenerateDelete<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ParameterUtil.GenerateWhereParams(parameters!).parameters),
            QueryType.SelectCount => (GenerateSelectCount<T>(db) + (string.IsNullOrEmpty(whereClause) ? string.Empty : " " + whereClause), ParameterUtil.GenerateWhereParams(parameters!).parameters),
            QueryType.RawExecute => (whereClause, ParameterUtil.GenerateWhereParams(parameters!).parameters),
            _ => throw new ArgumentOutOfRangeException(nameof(queryType), queryType, null)
        };
    }

    private static string GenerateSelect<T>(string? db = null)
    {
        var meta = GetMetadata<T>();
        var fields = string.Join(", ", meta.AllProperties);
        return db is null
            ? $"SELECT {fields} FROM {meta.TableName}"
            : $"SELECT {fields} FROM {db}.{meta.TableName}";
    }

    private static string GenerateSelectCount<T>(string? db = null)
    {

        var meta = GetMetadata<T>();
        return db is null
            ? $"SELECT COUNT(*) FROM {meta.TableName}"
            : $"SELECT COUNT(*) FROM {db}.{meta.TableName}";
    }

    private static string GenerateDelete<T>(string? db = null)
    {
        var meta = GetMetadata<T>();
        return db is null
            ? $"DELETE FROM {meta.TableName}"
            : $"DELETE FROM {db}.{meta.TableName}";
    }

    private static string GenerateUpdate<T>(string? db = null)
    {
        var meta = GetMetadata<T>();
        var setClause = string.Join(", ", meta.NonGeneratedProperties.Select(p => $"`{p}` = @{p}"));

        return db is null
            ? $"UPDATE {meta.TableName} SET {setClause}"
            : $"UPDATE {db}.{meta.TableName} SET {setClause}";
    }

    private static string GenerateInsert<T>(string? db = null)
    {
        var meta = GetMetadata<T>();
        var columns = string.Join(",", meta.NonGeneratedProperties);
        var values = string.Join(",", meta.NonGeneratedProperties.Select(p => $"@{p}"));

        return db is null
            ? $"INSERT INTO {meta.TableName}({columns}) VALUES({values})"
            : $"INSERT INTO {db}.{meta.TableName}({columns}) VALUES({values})";
    }

    public static (string query, DynamicParameters parameters) GenerateInsert<T>(T entity, string? db = null)
    {
        var meta = GetMetadata<T>();
        var columns = string.Join(",", meta.NonGeneratedProperties);
        var values = string.Join(",", meta.NonGeneratedProperties.Select(p => $"@{p}"));

        var query = db is null
            ? $"INSERT INTO {meta.TableName}({columns}) VALUES({values})"
            : $"INSERT INTO {db}.{meta.TableName}({columns}) VALUES({values})";

        return (query, BuildParameters(entity, meta.NonGeneratedProperties));
    }

    public static (string query, DynamicParameters parameters) GenerateUpdate<T>(T entity, string? db = null)
    {
        var meta = GetMetadata<T>();
        var setClause = string.Join(", ", meta.NonGeneratedProperties.Select(p => $"`{p}` = @{p}"));
        var whereClause = string.Join(" AND ", meta.KeyProperties.Select(k => $"`{k}` = @{k}"));

        var query = db is null
            ? $"UPDATE {meta.TableName} SET {setClause} WHERE {whereClause}"
            : $"UPDATE {db}.{meta.TableName} SET {setClause} WHERE {whereClause}";

        return (query, BuildParameters(entity, meta.NonGeneratedProperties.Concat(meta.KeyProperties)));
    }

    public static (string query, DynamicParameters parameters) GenerateDelete<T>(T entity, string? db = null)
    {
        var meta = GetMetadata<T>();
        var whereClause = string.Join(" AND ", meta.KeyProperties.Select(k => $"`{k}` = @{k}"));

        var query = db is null
            ? $"DELETE FROM {meta.TableName} WHERE {whereClause}"
            : $"DELETE FROM {db}.{meta.TableName} WHERE {whereClause}";

        return (query, BuildParameters(entity, meta.KeyProperties));
    }

    private static DynamicParameters BuildParameters<T>(T entity, IEnumerable<string> columnNames)
    {
        var parameters = new DynamicParameters();
        var type = typeof(T);

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var columnAttr = prop.GetCustomAttribute<ColumnAttribute>();
            var name = !string.IsNullOrEmpty(columnAttr?.Name) ? columnAttr.Name : prop.Name;

            if (columnNames.Contains(name))
                parameters.Add(name, prop.GetValue(entity));
        }

        return parameters;
    }

    private static readonly ConcurrentDictionary<Type, TypeMetadata> TypeCache = new();

    private sealed record TypeMetadata(
        string TableName,
        string[] AllProperties,
        string[] NonGeneratedProperties,
        string[] KeyProperties);

    private static TypeMetadata GetMetadata<T>()
    {
        return TypeCache.GetOrAdd(typeof(T), _ =>
        {
            var type = typeof(T);
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var allNames = new string[props.Length];
            var nonGenerated = new List<string>(props.Length);
            var keys = new List<string>();

            for (var i = 0; i < props.Length; i++)
            {
                var columnAttr = props[i].GetCustomAttribute<ColumnAttribute>();
                var name = !string.IsNullOrEmpty(columnAttr?.Name) ? columnAttr.Name : props[i].Name;
                allNames[i] = name;

                if (props[i].GetCustomAttribute<DatabaseGeneratedAttribute>() == null)
                    nonGenerated.Add(name);

                if (props[i].GetCustomAttribute<KeyAttribute>() != null)
                    keys.Add(name);
            }

            var tableAttr = type.GetCustomAttribute<TableAttribute>(false);
            var tableName = tableAttr?.Name ?? type.Name;

            return new TypeMetadata(tableName, allNames, nonGenerated.ToArray(), keys.ToArray());
        });
    }

    public static string GetColumnName(PropertyInfo property)
    {
        var columnAttribute = property.GetCustomAttribute<ColumnAttribute>();
        return columnAttribute?.Name ?? property.Name;
    }

    public static string GetTableName<T>()
    {
        var tableAttribute = typeof(T).GetCustomAttribute<TableAttribute>();
        return tableAttribute?.Name ?? typeof(T).Name;
    }
}