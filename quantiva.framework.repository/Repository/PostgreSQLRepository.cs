using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using quantiva.framework.repository.DataSource;
using quantiva.framework.repository.Service;

namespace quantiva.framework.repository.Repository;

public class PostgreSQLRepository(IDataSource dataSource,
    IMasiveService masiveService) : SQLRepository(dataSource, masiveService)
{
}
