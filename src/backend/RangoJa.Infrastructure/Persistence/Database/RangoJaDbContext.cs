using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Database;

public class RangoJaDbContext : DbContext
{
    public RangoJaDbContext(DbContextOptions<RangoJaDbContext> options) : base(options)
    {
    }

    public DbSet<HealthTest> HealthTests=> Set<HealthTest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RangoJaDbContext).Assembly);
    }
}
