using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Dapper;

namespace quantiva.framework.repository;

public class BaseRepository
{
    public static DynamicParameters ToParameters(params (string, object)[] parameters) =>
        new(parameters.ToList().ToDictionary());

    public static DynamicParameters ToParameters(params (string, DbOperator, object)[] parameters)
    {
        var dynamicParameters = new DynamicParameters();
        
        foreach (var parameter in parameters)
            dynamicParameters.Add(parameter.Item1, parameter.Item3);
        
        return dynamicParameters;
    }
    
    public static DynamicParameters ToParameters(IDictionary<string, object> dictionary) => new(dictionary);
    
    public static Dictionary<string, object?> ToDictionary(object? obj)
    {
        if (obj == null) 
            throw new Exception("Object is null");
        
        var dictionary = new Dictionary<string, object?>();
        foreach (var property in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            dictionary[property.Name] = property.GetValue(obj);
        }
        return dictionary;
    }
    
    public static string GenerateDelete<T>(string? database = null!)
    {
        var table = GetTableName<T>();
        return database is null ? $"DELETE FROM {table} " : $"DELETE FROM {database}.{table} ";
    }

    public static string GenerateWhereParams(IDictionary<string, object?> dictionary)
    {
        var where = "WHERE ";
        var lenght = dictionary.Count;
        foreach (var parameter in dictionary)
        {
            where += lenght is 1 ? $"{parameter.Key} = @{parameter.Key}" : $"{parameter.Key} = @{parameter.Key} AND ";
            lenght--;
        }
        return where;
    }

    public static string GenerateWhereParams(params (string, DbOperator,object)[] parameters)
    {
        var where = "WHERE ";
        var lenght = parameters.Count();
        
        foreach (var parameter in parameters)
        {
            if (parameter.Item2 == DbOperator.Like)
            {
                where += lenght is 1 
                    ? $"{parameter.Item1} LIKE CONCAT('%', @{parameter.Item1}, '%')" 
                    : $"{parameter.Item1} LIKE CONCAT('%', @{parameter.Item1}, '%') AND ";
            }
            else
            {
                var op = parameter.Item2 switch
                {
                    DbOperator.Equal => "=",
                    DbOperator.NotEqual => "!=",
                    DbOperator.GreaterThan => ">",
                    DbOperator.LessThan => "<",
                    DbOperator.GreaterThanOrEqual => ">=",
                    DbOperator.LessThanOrEqual => "<=",
                    DbOperator.Distinct => "<>",
                    _ => throw new ArgumentOutOfRangeException()
                };
                
                where += lenght is 1 
                    ? $"{parameter.Item1} {op} @{parameter.Item1}" 
                    : $"{parameter.Item1} {op} @{parameter.Item1} AND ";
            }
            
            lenght--;
        }
        return where;
    }
    
    public static string GenerateWhereParams(params (string, object)[] parameters)
    {
        var where = "WHERE ";
        var lenght = parameters.Count();
        foreach (var parameter in parameters)
        {
            where += lenght is 1 ? $"{parameter.Item1} = @{parameter.Item1}" : $"{parameter.Item1} = @{parameter.Item1} AND ";
            lenght--;
        }
        return where;
    }
    
    private static string GetTableName<T>()
    {
        var entityType = typeof(T);
        var tableAttribute = entityType.GetCustomAttribute<TableAttribute>(false);
        return tableAttribute != null ? tableAttribute.Name : typeof(T).Name;
    }
    
    public static string GenerateSelect<T>(string? db = null)
    {
        var fields = "";
        var table = GetTableName<T>();
        var properties = typeof(T).GetProperties().Select(x => x.Name).ToList();
        var lenght = properties.Count;
        properties.ForEach(property =>
        {
            fields += lenght is 1 ? $"{property}" : $"{property}, ";
            lenght--;
        });

        return db is null ? $"SELECT {fields} FROM {table}" : $"SELECT {fields} FROM {db}.{table}";
    }

    public static string GenerateCount<T>(string? db = null)
    {
        var table = GetTableName<T>();
        return $"SELECT COUNT(*) FROM {db ?? String.Empty}.{table}";
    }

    
    public static string GenerateInsert<T>(string db = null!)
    {
        var columns = "";
        object values = "";
        var table = GetTableName<T>();
        var properties = typeof(T).GetProperties().Select(x => x.Name).ToList();
        var lenght = properties.Count;

        properties.ForEach(property =>
        {
            if (property is not "Id")
            {
                columns += lenght is 1 ? property : $"{property},";
                values += lenght is 1 ? $"@{property}" : $"@{property},";
            }
            lenght--;
        });

        if (db != null!)
            return $"INSERT INTO {db}.{table}({columns}) VALUES({values}) RETURNING Id;";

        return $"INSERT INTO {table}({columns}) VALUES({values}) RETURNING Id;";
    }
    
    public static string GenerateUpdate<T>(string db = null!)
    {
        var table = GetTableName<T>();
        var update = db == null! ? $"UPDATE {table} SET " : $"UPDATE {db}.{table} SET ";
        var properties = typeof(T).GetProperties().Select(x => x.Name).ToList();
        var lenght = properties.Count;
        properties.ForEach(property =>
        {
            if (property is not "Id") update += lenght is 1 ? $"`{property}` = @{property}" : $"`{property}` = @{property}, ";
            lenght--;
        });
        return update;
    }
}