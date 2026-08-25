using Microsoft.AspNetCore.Http;
using quantiva.framework.repository.Connection.UoW;

namespace quantiva.framework.repository.Transaction;

public class TransactionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUnitOfWork uow)
    {
        
    }
}