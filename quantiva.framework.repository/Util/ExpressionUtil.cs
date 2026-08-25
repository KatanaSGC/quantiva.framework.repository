using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;

namespace quantiva.framework.repository.Util;

public static class ExpressionUtil
{
    public static (string whereClause, DynamicParameters parameters) GenerateWhereClause<T>(Expression<Func<T, bool>> predicate)
    {
        var parameters = new Dictionary<string, object>();
        var paramIndex = 0;
        var whereClause = TranslateExpression(predicate.Body, parameters, ref paramIndex);
        var dynamicParameters = new DynamicParameters(parameters);        

        return (string.IsNullOrEmpty(whereClause) ? string.Empty : $"WHERE {whereClause}", dynamicParameters);
    }

    private static string TranslateExpression(Expression expression, Dictionary<string, object> parameters, ref int paramIndex, string? columnName = null)
    {
        return expression switch
        {
            BinaryExpression binary => TranslateBinaryExpression(binary, parameters, ref paramIndex),
            MethodCallExpression methodCall => TranslateMethodCall(methodCall, parameters, ref paramIndex),
            MemberExpression member => GetColumnName(member),
            ConstantExpression constant => AddParameter(constant.Value, parameters, ref paramIndex, columnName),
            UnaryExpression unary => TranslateExpression(unary.Operand, parameters, ref paramIndex, columnName),
            _ => throw new NotSupportedException($"Expression type {expression.GetType().Name} is not supported")
        };
    }

    private static string TranslateBinaryExpression(BinaryExpression binary, Dictionary<string, object> parameters, ref int paramIndex)
    {
        var op = binary.NodeType switch
        {
            ExpressionType.Equal => "=",
            ExpressionType.NotEqual => "<>",
            ExpressionType.GreaterThan => ">",
            ExpressionType.GreaterThanOrEqual => ">=",
            ExpressionType.LessThan => "<",
            ExpressionType.LessThanOrEqual => "<=",
            ExpressionType.AndAlso => "AND",
            ExpressionType.OrElse => "OR",
            _ => throw new NotSupportedException($"Operator {binary.NodeType} is not supported")
        };

        // Logical operators combine two sub-expressions
        if (binary.NodeType is ExpressionType.AndAlso or ExpressionType.OrElse)
        {
            var left = TranslateExpression(binary.Left, parameters, ref paramIndex);
            var right = TranslateExpression(binary.Right, parameters, ref paramIndex);
            return $"{left} {op} {right}";
        }

        // Comparison: left is a column, right is a value
        var column = TranslateExpression(binary.Left, parameters, ref paramIndex);
        var value = GetValue(binary.Right);
        var paramName = AddParameter(value, parameters, ref paramIndex, column);

        // Handle null comparisons
        if (value is null || value == DBNull.Value)
        {
            return binary.NodeType == ExpressionType.Equal
                ? $"{column} IS NULL"
                : $"{column} IS NOT NULL";
        }

        return $"{column} {op} {paramName}";
    }

    private static string TranslateMethodCall(MethodCallExpression methodCall, Dictionary<string, object> parameters, ref int paramIndex)
    {
        var column = TranslateExpression(methodCall.Object!, parameters, ref paramIndex);
        var value = GetValue(methodCall.Arguments[0]);
        var paramName = AddParameter(value, parameters, ref paramIndex, column);

        return methodCall.Method.Name switch
        {
            "Contains" when methodCall.Object?.Type == typeof(string) => 
                $"{column} LIKE CONCAT('%', {paramName}, '%')",
            "StartsWith" when methodCall.Object?.Type == typeof(string) => 
                $"{column} LIKE CONCAT({paramName}, '%')",
            "EndsWith" when methodCall.Object?.Type == typeof(string) => 
                $"{column} LIKE CONCAT('%', {paramName})",
            "Equals" => $"{column} = {paramName}",
            _ => throw new NotSupportedException($"Method {methodCall.Method.Name} is not supported")
        };
    }

    private static string AddParameter(object? value, Dictionary<string, object> parameters, ref int paramIndex, string? columnName = null)
    {
        var baseName = columnName ?? $"p{paramIndex}";
        var paramName = $"@{baseName}";
        var counter = 1;
        
        // Handle duplicate column names
        while (parameters.ContainsKey(paramName))
        {
            paramName = $"@{baseName}{counter++}";
        }
        
        parameters[paramName] = value ?? DBNull.Value;
        paramIndex++;
        return paramName;
    }

    private static object? GetValue(Expression expression)
    {
        if (expression is ConstantExpression constant)
            return constant.Value;
        
        if (expression is MemberExpression member)
        {
            var objectMember = Expression.Convert(member, typeof(object));
            var getterLambda = Expression.Lambda<Func<object>>(objectMember);
            return getterLambda.Compile()();
        }

        throw new NotSupportedException($"Cannot get value from {expression.GetType().Name}");
    }

    private static string GetColumnName(MemberExpression memberExpression)
    {
        var property = memberExpression.Member as PropertyInfo;
        if (property == null)
            return memberExpression.Member.Name;

        var columnAttribute = property.GetCustomAttribute<ColumnAttribute>();
        return columnAttribute?.Name ?? property.Name;
    }
}