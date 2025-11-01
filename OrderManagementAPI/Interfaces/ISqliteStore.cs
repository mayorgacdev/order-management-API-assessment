using System;
using Microsoft.Data.Sqlite;

namespace OrderManagementAPI.Interfaces;

public interface ISqliteStore
{
    public SqliteConnection CreateConnectionFactory();
}
