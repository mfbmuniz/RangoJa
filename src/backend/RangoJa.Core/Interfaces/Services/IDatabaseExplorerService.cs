using System;
using System.Collections.Generic;
using System.Text;

using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IDatabaseExplorerService
{
    IEnumerable<string> GetTables();

    IEnumerable<DatabaseColumnResponse> GetTableSchema(string tableName);

    SqlQueryResponse ExecuteQuery(string sql);
}