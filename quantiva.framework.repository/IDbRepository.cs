namespace quantiva.framework.repository;

public interface IDbRepository
{
    bool ValidateConnection();

    Task<int> Count<T>();
    Task<int> Count<T>(params (string, object)[]? parameters);
    Task<int> Count<T>(params (string, DbOperator,object)[] parameters);
    Task<int> Count<T>(string database, params (string, object)[]? parameters);
    Task<int> Count<T>(string database, params (string, DbOperator,object)[] parameters);
    
    
    Task<int> InsertAsync<T>(T entity, string? database= null);
    Task<int> UpdateAsync<T>(T entity, string? database= null);
    Task<int> DeleteAsync<T>(T entity, string? database= null);
    
    Task<IEnumerable<T>> GetAllAsync<T>();
    Task<IEnumerable<T>> GetAllAsync<T>(string database); 
    
    Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey);
    Task<IEnumerable<T>> GetAllAsync<T>(int page , int pageSize, string orderKey, string database); 
    
    Task<IEnumerable<T>> GetAllAsync<T>(params (string, object)[]? parameters);
    Task<IEnumerable<T>> GetAllAsync<T>(string database, params (string, object)[]? parameters);
    
    Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, params (string, object)[]? parameters);
    Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, string database, params (string, object)[]? parameters);
    
    Task<T?> GetAsync<T>(params (string, object)[]? parameters);
    Task<T?> GetAsync<T>(string database, params (string, object)[]? parameters);
    
    Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, params (string, DbOperator,object)[] parameters);
    Task<IEnumerable<T>> GetAllAsync<T>(int page, int pageSize, string orderKey, string? database, params (string, DbOperator,object)[] parameters);
}