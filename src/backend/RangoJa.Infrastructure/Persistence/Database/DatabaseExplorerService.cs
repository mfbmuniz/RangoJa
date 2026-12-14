using System;
using System.Collections.Generic;
using System.Text;

using System.Diagnostics;
using Microsoft.Data.Sqlite;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.Infrastructure.Persistence.Database;

public sealed class DatabaseExplorerService
    : IDatabaseExplorerService
{
    private readonly SqliteDatabase _database;

    private const int MaximumRows = 1000;

    public DatabaseExplorerService(
        SqliteDatabase database)
    {
        _database = database;
    }

    private SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(
            _database.ConnectionString);

        try
        {
            connection.Open();

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }
    }

    public IEnumerable<string> GetTables()
    {
        using var connection = CreateConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT name
            FROM sqlite_master
            WHERE type = 'table'
              AND name NOT LIKE 'sqlite_%'
            ORDER BY name;
            """;

        using var reader = command.ExecuteReader();

        var tables = new List<string>();

        while (reader.Read())
        {
            tables.Add(reader.GetString(0));
        }

        return tables;
    }

    public IEnumerable<DatabaseColumnResponse> GetTableSchema(
        string tableName)
    {
        using var connection = CreateConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                name,
                type,
                "notnull",
                dflt_value,
                pk
            FROM pragma_table_info($tableName)
            ORDER BY cid;
            """;

        command.Parameters.AddWithValue(
            "$tableName",
            tableName);

        using var reader = command.ExecuteReader();

        var columns = new List<DatabaseColumnResponse>();

        while (reader.Read())
        {
            var isPrimaryKey = reader.GetInt32(4) > 0;

            columns.Add(new DatabaseColumnResponse
            {
                Name = reader.GetString(0),

                DataType = reader.GetString(1),

                IsNullable =
                    reader.GetInt32(2) == 0
                    && !isPrimaryKey,

                DefaultValue = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),

                IsPrimaryKey = isPrimaryKey
            });
        }

        return columns;
    }

    public SqlQueryResponse ExecuteQuery(string sql)
    {
        ValidateQuery(sql);

        var stopwatch = Stopwatch.StartNew();

        using var connection = CreateConnection();

        // Proteção adicional contra alterações no banco.
        using (var readOnlyCommand =
               connection.CreateCommand())
        {
            readOnlyCommand.CommandText =
                "PRAGMA query_only = ON;";

            readOnlyCommand.ExecuteNonQuery();
        }

        using var command = connection.CreateCommand();

        command.CommandText = sql;

        command.CommandTimeout = 10;

        using var reader = command.ExecuteReader();

        var result = new SqlQueryResponse();

        // Identifica os nomes das colunas.
        for (var i = 0; i < reader.FieldCount; i++)
        {
            var columnName = reader.GetName(i);

            // Evita nomes duplicados em consultas com JOIN.
            var uniqueName = columnName;

            var suffix = 2;

            while (result.Columns.Contains(uniqueName))
            {
                uniqueName = $"{columnName}_{suffix++}";
            }

            result.Columns.Add(uniqueName);
        }

        // Realiza a leitura dos registros.
        while (reader.Read())
        {
            if (result.Rows.Count >= MaximumRows)
            {
                result.IsTruncated = true;

                break;
            }

            var row = new Dictionary<string, object?>();

            for (var i = 0; i < reader.FieldCount; i++)
            {
                var columnName = result.Columns[i];

                row[columnName] = reader.IsDBNull(i)
                    ? null
                    : reader.GetValue(i);
            }

            result.Rows.Add(row);
        }

        stopwatch.Stop();

        result.RowCount = result.Rows.Count;

        result.ExecutionTimeMs =
            stopwatch.ElapsedMilliseconds;

        return result;
    }

    private static void ValidateQuery(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            throw new ArgumentException(
                "SQL query cannot be empty.");
        }

        var normalizedSql = sql.Trim();

        // Permite um ponto e vírgula ao final da consulta.
        normalizedSql = normalizedSql
            .TrimEnd(';')
            .TrimEnd();

        // Bloqueia múltiplas instruções SQL.
        if (normalizedSql.Contains(';'))
        {
            throw new ArgumentException(
                "Multiple SQL statements are not allowed.");
        }

        // Aceita apenas consultas iniciadas por SELECT.
        var isSelect =
            normalizedSql.StartsWith(
                "SELECT ",
                StringComparison.OrdinalIgnoreCase)

            || normalizedSql.StartsWith(
                "SELECT\n",
                StringComparison.OrdinalIgnoreCase)

            || normalizedSql.StartsWith(
                "SELECT\r",
                StringComparison.OrdinalIgnoreCase)

            || normalizedSql.StartsWith(
                "SELECT\t",
                StringComparison.OrdinalIgnoreCase);

        if (!isSelect)
        {
            throw new ArgumentException(
                "Only SELECT queries are allowed.");
        }
    }
}