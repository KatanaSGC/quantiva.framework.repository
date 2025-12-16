using System.Data;
using MySql.Data.MySqlClient;

namespace quantiva.framework.repository;

public class DatabaseConnection(string connectionString)
{
    public IDbConnection CreateConnection()
    {
        return new MySqlConnection(connectionString);
    }
}