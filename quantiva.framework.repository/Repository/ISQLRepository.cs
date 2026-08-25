using System.Linq.Expressions;

namespace quantiva.framework.repository.Repository;

public interface ISQLRepository
{
    Task<T?> QuerySingle<T>(Expression<Func<T, bool>> predicate, string? database = null);
    Task<IEnumerable<T>> QueryList<T>(Expression<Func<T, bool>> predicate, string? database = null);
    Task<T?> QuerySingle<T>(string? database = null, params (string, object)[]? parameters);
    Task<IEnumerable<T>> QueryList<T>(string? database = null, params (string, object)[]? parameters);

    Task<int> Count<T>(Expression<Func<T, bool>> predicate, string? database = null);
    Task<int> Count<T>(string? database = null, params (string, object)[]? parameters);

    Task<int> Insert<T>(T entity, string? database= null);
    Task<int> InsertMasive<T>(List<T> entities, string? database= null);
    
    Task<int> Update<T>(T entity, string? database= null);
    Task<int> Delete<T>(T entity, string? database= null);

    
    Task RawExecute<T>(string query, string database, Expression<Func<T, bool>> predicate);
    Task<T?> RawQuery<T>(string query, string database, Expression<Func<T, bool>> predicate);
    Task<IEnumerable<T>> RawQueryList<T>(string query, string database, Expression<Func<T, bool>> predicate);

    Task RawExecute<T>(string query, string database, params (string, object)[] parameters);
    Task<T?> RawQuery<T>(string query, string database, params (string, object)[] parameters);
    Task<IEnumerable<T>> RawQueryList<T>(string query, string database, params (string, object)[] parameters);
}