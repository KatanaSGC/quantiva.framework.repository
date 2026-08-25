using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Service;
using quantiva.framework.repository.Util;

namespace quantiva.framework.repository.Repository;

public class OracleRepository(IDataSource dataSource,
    IMasiveService masiveService) : SQLRepository(dataSource, masiveService)
{
    public override async Task<int> Insert<T>(T entity, string? database = null)
    {
        var generatedQuery = SqlGeneratorUtil.GenerateQuery<T>(null, SqlGeneratorUtil.QueryType.Insert, database);
        await DataSource.ExecuteInsert(generatedQuery.query, generatedQuery.parameters);
        return await DataSource.QuerySingle<int>($"SELECT \"{SqlGeneratorUtil.GetTableName<T>()}_SEQ\".CURRVAL FROM DUAL");
    }
}
