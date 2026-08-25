using Dapper;

namespace quantiva.framework.repository.DataSource;

public interface IDataSource
{
    Task<int> ExecuteInsert(string query, DynamicParameters parameters);

    Task<List<T>> QueryList<T>(string query, DynamicParameters parameters);
    Task<List<T>> QueryList<T>(string query);
    Task<T?> QuerySingle<T>(string query, DynamicParameters parameters);
    Task<T?> QuerySingle<T>(string query);

    Task<int> ExecuteUpdateDelete(string query, DynamicParameters parameters);
}
