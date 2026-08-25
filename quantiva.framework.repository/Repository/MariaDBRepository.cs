using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Service;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Repository;

public class MariaDBRepository(IDataSource dataSource,
    IMasiveService masiveService) : SQLRepository(dataSource, masiveService)
{
    public override async Task<int> Insert<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateInsert(entity, database);
        return await DataSource.QuerySingle<int>($"{generatedQuery.query}; SELECT LAST_INSERT_ID();", generatedQuery.parameters);
    }
}
