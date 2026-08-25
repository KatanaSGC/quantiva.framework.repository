using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;

namespace quantiva.framework.repository.Service;

public interface IMasiveService
{
    (string query, DynamicParameters parameters) GenerateInsertQuery<T>(List<T> entities, string? database = null);
}