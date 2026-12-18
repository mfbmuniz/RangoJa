using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace RangoJa.Infrastructure.Persistence.Database;

public sealed class SqliteDatabase : IDisposable
{
    private readonly SqliteConnection _keepAliveConnection;
    // Mantém uma conexão aberta durante toda a execução da API,
    // garantindo a existência do banco SQLite em memória.
    public string ConnectionString
    {
        get;
    }

    public SqliteDatabase(string connectionString)
    {
        ConnectionString = connectionString;
        _keepAliveConnection = new SqliteConnection(connectionString);
        try
        {
            _keepAliveConnection.Open();
        }
        catch
        {
            _keepAliveConnection.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        _keepAliveConnection.Dispose();
    }
}
