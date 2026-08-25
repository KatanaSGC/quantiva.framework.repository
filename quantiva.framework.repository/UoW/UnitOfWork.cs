using System.Data;

namespace quantiva.framework.repository.Connection.UoW;

public class UnitOfWork : IUnitOfWork
{
    public UnitOfWork(IDatabaseConnection databaseConnection)
    {
        _connection = databaseConnection.CreateConnection();
    }

    private readonly IDbConnection _connection;
    private IDbTransaction? _transaction;
    private bool _disposed;

    public IDbConnection Connection => _connection;
    public IDbTransaction Transaction => _transaction!;

    public bool IsStarted => _transaction != null;

    public void BeginTransaction()
    {
        if (_connection.State != ConnectionState.Open)
        {
            _connection.Open();
        }

        _transaction ??= _connection.BeginTransaction();
    }

    public void Commit()
    {
        try
        {
            _transaction?.Commit();
        }
        catch
        {
            _transaction?.Rollback();
            throw;
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public void Rollback()
    {
        try
        {
            _transaction?.Rollback();
        }
        finally
        {
            DisposeTransaction();
        }
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                DisposeTransaction();
                if (_connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                    _connection.Dispose();
                }
            }
            _disposed = true;
        }
    }
}