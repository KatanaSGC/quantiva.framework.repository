using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Service;

public class SQLiteMasiveService : IMasiveService
{
    public (string query, DynamicParameters parameters) GenerateInsertQuery<T>(List<T> entities, string? database = null)
    {
        if (entities == null || entities.Count == 0)
            throw new ArgumentException("The entities list cannot be null or empty.", nameof(entities));

        if (entities.Count > 500)
            throw new ArgumentException("SQLite massive insert is limited to 500 rows per operation.", nameof(entities));

        var tableName = $"\"{SqlGeneratorUtil.GetTableName<T>()}\"";
        if (!string.IsNullOrEmpty(database))
            tableName = $"\"{database}\".{tableName}";

        var properties = typeof(T).GetProperties();
        var columns = string.Join(", ", properties.Select(p => $"\"{SqlGeneratorUtil.GetColumnName(p)}\""));

        var statements = new List<string> { "BEGIN TRANSACTION;" };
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
            statements.Add($"INSERT INTO {tableName} ({columns}) VALUES ({string.Join(", ", rowParams)});");
        }

        statements.Add("COMMIT;");

        var query = string.Join("\n", statements);
        return (query, parameters);
    }
}
