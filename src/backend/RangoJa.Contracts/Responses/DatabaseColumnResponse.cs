using System;
using System.Collections.Generic;
using System.Text;

namespace RangoJa.Contracts.Responses;

public class DatabaseColumnResponse
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsNullable
    {
        get; set;
    }
    public bool IsPrimaryKey
    {
        get; set;
    }
    public string? DefaultValue
    {
        get; set;
    }
}
