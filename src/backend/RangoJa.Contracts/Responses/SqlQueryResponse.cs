using System;
using System.Collections.Generic;
using System.Text;

namespace RangoJa.Contracts.Responses;

public class SqlQueryResponse
{
    public List<string> Columns { get; set; } = [];
    public List<Dictionary<string, object?>> Rows { get; set; } = [];
    public int RowCount
    {
        get; set;
    }
    public long ExecutionTimeMs
    {
        get; set;
    }
    public bool IsTruncated
    {
        get; set;
    }
}
