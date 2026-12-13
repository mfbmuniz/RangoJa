using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public class HealthRepository : IHealthRepository
{
    private readonly RangoJaDbContext _context;

    public HealthRepository(RangoJaDbContext context)
    {
        _context = context;
    }

    public HealthTest Insert(HealthTest entity)
    {
        _context.HealthTests.Add(entity);

        _context.SaveChanges();

        return entity;
    }

    public IEnumerable<HealthTest> GetAll()
    {
        return _context.HealthTests
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToList();
    }
}
