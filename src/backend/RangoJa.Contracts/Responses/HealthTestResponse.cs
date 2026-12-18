using System;
using System.Collections.Generic;
using System.Text;

namespace RangoJa.Contracts.Responses;

public class HealthTestResponse
{
    public long Id
    {
        get; set;
    }
    public string Mensagem { get; set; } = string.Empty;
}
