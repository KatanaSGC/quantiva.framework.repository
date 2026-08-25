using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;

namespace quantiva.framework.repository.Util;

public class ParameterUtil
{
    public static (string whereClause, DynamicParameters parameters) GenerateWhereParams(params (string, object)[] parameters)
    {
        var clauses = new string[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
            clauses[i] = $"{parameters[i].Item1} = @{parameters[i].Item1}";
        return ("WHERE " + string.Join(" AND ", clauses), ToParameters(parameters));
    }

    public static (string whereClause, DynamicParameters parameters) GenerateWhereParams(params (string, DbOperator, object)[] parameters)
    {
        var clauses = new string[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            var (name, op, _) = parameters[i];
            clauses[i] = op == DbOperator.Like
                ? $"{name} LIKE CONCAT('%', @{name}, '%')"
                : $"{name} {OpToSql(op)} @{name}";
        }
        return ("WHERE " + string.Join(" AND ", clauses), ToParameters(parameters));
    }

    private static string OpToSql(DbOperator op) => op switch
    {
        DbOperator.Equal => "=",
        DbOperator.NotEqual => "!=",
        DbOperator.GreaterThan => ">",
        DbOperator.LessThan => "<",
        DbOperator.GreaterThanOrEqual => ">=",
        DbOperator.LessThanOrEqual => "<=",
        DbOperator.Distinct => "<>",
        _ => throw new ArgumentOutOfRangeException(nameof(op))
    };

    public static DynamicParameters ToParameters(params (string, object)[] parameters) =>
    new(parameters.ToDictionary());

    public static DynamicParameters ToParameters(params (string, DbOperator, object)[] parameters)
    {
        var dp = new DynamicParameters();
        foreach (var (name, _, value) in parameters)
            dp.Add(name, value);
        return dp;
    }
}