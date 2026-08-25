using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Service;

public class MySQLMasiveService : IMasiveService
{
    public (string query, DynamicParameters parameters) GenerateInsertQuery<T>(List<T> entities, string? database = null)
    {
        if (entities == null || entities.Count == 0)
            throw new ArgumentException("The entities list cannot be null or empty.", nameof(entities));

        var tableName = SqlGeneratorUtil.GetTableName<T>();
        if (!string.IsNullOrEmpty(database))
            tableName = $"{database}.{tableName}";

        var properties = typeof(T).GetProperties();
        var columns = string.Join(", ", properties.Select(SqlGeneratorUtil.GetColumnName));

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