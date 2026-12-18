using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public class HealthTestRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Mensagem { get; set; } = string.Empty;
}
