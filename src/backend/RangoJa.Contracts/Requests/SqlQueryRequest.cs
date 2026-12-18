using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public class SqlQueryRequest
{
    [Required]
    [StringLength(10000)]
    public string Sql { get; set; } = string.Empty;
}
