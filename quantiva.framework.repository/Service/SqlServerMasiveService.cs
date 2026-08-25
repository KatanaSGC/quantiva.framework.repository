using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Service;

public class SqlServerMasiveService : IMasiveService
{
    public (string query, DynamicParameters parameters) GenerateInsertQuery<T>(List<T> entities, string? database = null)
    {
        if (entities == null || entities.Count == 0)
            throw new ArgumentException("The entities list cannot be null or empty.", nameof(entities));

        if (entities.Count > 1000)
            throw new ArgumentException("SQL Server does not allow inserting more than 1000 rows in a single statement.", nameof(entities));

        var tableName = $"[{SqlGeneratorUtil.GetTableName<T>()}]";
        if (!string.IsNullOrEmpty(database))
            tableName = $"[{database}].{tableName}";

        var properties = typeof(T).GetProperties();
        var columns = string.Join(", ", properties.Select(p => $"[{SqlGeneratorUtil.GetColumnName(p)}]"));

        var values = new List<string>();
        var parameters = new DynamicParameters();

        for (int i = 0; i < entities.Count; i++)
        {
            var rowParams = new List<string>();
            foreach (var property in properties)
            {
                var paramName = $"@{SqlGeneratorUtil.GetColumnName(property)}_{i}";
                rowParams.Add(paramName);
                parameters.Add(paramName, property.GetValue(entities[i]));
            }
            values.Add($"({string.Join(", ", rowParams)})");
        }

        var query = $"INSERT INTO {tableName} ({columns}) VALUES {string.Join(", ", values)}";
        return (query, parameters);
    }
}
