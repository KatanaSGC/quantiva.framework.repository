using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Service;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Repository;

public class SqlServerRepository(IDataSource dataSource,
    IMasiveService masiveService) : SQLRepository(dataSource, masiveService)
{
    public override async Task<int> Insert<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery<T>(null, SqlGeneratorUtil.QueryType.Insert, database);
        var query = generatedQuery.query.Replace("VALUES", "OUTPUT inserted.id VALUES");
        return await DataSource.QuerySingle<int>(query, generatedQuery.parameters);
    }
}
