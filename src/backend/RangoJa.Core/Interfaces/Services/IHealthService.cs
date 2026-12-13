using System;
using System.Collections.Generic;
using System.Text;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IHealthService
{
    HealthTestResponse Insert(HealthTestRequest request);

    IEnumerable<HealthTestResponse> GetAll();
}
