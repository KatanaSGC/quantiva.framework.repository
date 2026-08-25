using System.Data;

namespace quantiva.framework.repository.Connection.UoW;

public interface IUnitOfWork
{
    IDbConnection Connection { get; }
    IDbTransaction Transaction { get; }
    public bool IsStarted { get; }
    void BeginTransaction();
    void Commit();
    void Rollback();
}