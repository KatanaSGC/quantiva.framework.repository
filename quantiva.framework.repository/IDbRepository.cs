namespace quantiva.framework.repository;

public interface IDbRepository
{
    Task<int> InsertAsync<T>(T entity, string? database= null);
    Task<int> UpdateAsync<T>(T entity, string? database= null);
    Task<int> DeleteAsync<T>(T entity, string? database= null);
    
    Task<IEnumerable<T>> GetAllAsync<T>();
    Task<IEnumerable<T>> GetAllAsync<T>(string database); 
    
    Task<IEnumerable<T>> GetAllAsync<T>(params (string, object)[]? parameters);
    Task<IEnumerable<T>> GetAllAsync<T>(string database, params (string, object)[]? parameters);

    
    Task<T?> GetAsync<T>(params (string, object)[]? parameters);
    Task<T?> GetAsync<T>(string database, params (string, object)[]? parameters);
    
}