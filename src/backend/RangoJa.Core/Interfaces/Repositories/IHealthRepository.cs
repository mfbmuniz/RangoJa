using System;
using System.Collections.Generic;
using System.Text;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IHealthRepository
{
    HealthTest Insert(HealthTest entity);
    IEnumerable<HealthTest> GetAll();
}
