using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Options;

namespace OrderManagementAPI.Stores;

public class SqliteStore : ISqliteStore
{
    public SqliteStoreOptions _options;
    public SqliteStore(IOptions<SqliteStoreOptions> options)
    {
        _options = options.Value;
    }
    public SqliteConnection CreateConnectionFactory()
    {
        var connectionString = _options.ConnectionString;
        return new SqliteConnection(connectionString);
    }
}
