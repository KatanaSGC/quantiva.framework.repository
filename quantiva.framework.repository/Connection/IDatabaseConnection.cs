using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace quantiva.framework.repository.Connection;

public interface IDatabaseConnection
{
    DbConnection CreateConnection();
}